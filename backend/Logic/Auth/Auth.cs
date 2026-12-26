


using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

public class Auth
{
    private readonly DB _dbconnection;
    private readonly Tokens _token;
    private readonly SendMail _sendMail;
    private readonly ILogger<Auth> _logger;


    public Auth(DB dB, Tokens tokens, SendMail sendMail, ILogger<Auth> logger)
    {
        this._dbconnection = dB;    
        this._token = tokens; 
        this._sendMail = sendMail;
        this._logger = logger;
    }

    public async Task<bool> SendVerificationCodeToUser(EmailVeifyDto emailVeify)
    {
        await using NpgsqlConnection connection = _dbconnection.CreateDatabaseConnection();
        
        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync();

        try
        {
            await connection.OpenAsync();
            await using (NpgsqlCommand command1 = new NpgsqlCommand("SELECT 1 FROM users WHERE email = @email FOR UPDATE", connection, transaction))
            {
                command1.Parameters.AddWithValue("email", emailVeify.Email);
                

                Object? isFound = await command1.ExecuteScalarAsync();

                if (isFound != null)
                {
                    throw new AppError(409, "این ایمیل درحال حاضر متعلق به شخص دیگری است");
                }
            }

            bool isEmailExists = false;

            await using (NpgsqlCommand command2 = new NpgsqlCommand("SELECT 1 FROM emailverifing WHERE email = @email FOR UPDATE", connection, transaction))
            {
                command2.Parameters.AddWithValue("email", emailVeify.Email);

                Object? isFound = await command2.ExecuteScalarAsync();

                if (isFound != null)
                {
                    isEmailExists = true;
                }
            }
            string Code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
            if (isEmailExists == false)
            {
                await using (NpgsqlCommand command3 = new NpgsqlCommand("INSERT INTO emailverifing(email, code_hash, expires_time) VALUES(@email, @code_hash, NOW() + INTERVAL '10 minutes')", connection, transaction))
                {
                    command3.Parameters.AddWithValue("email", emailVeify.Email);
                    command3.Parameters.AddWithValue("code_hash", BCrypt.Net.BCrypt.HashPassword(Code));

                    int isAdd = await command3.ExecuteNonQueryAsync();

                    if (isAdd == 0)
                    {
                        throw new AppError(500, "مشکلی پیش امد دوباره امتحان کنید");
                    }
                }
            }

            else
            {
                await using (NpgsqlCommand command4 = new NpgsqlCommand("SELECT verify_attempts, ban_until FROM emailverifing WHERE email = @email", connection, transaction))
                {
                    command4.Parameters.AddWithValue("email", emailVeify.Email);

                    await using (NpgsqlDataReader reader1 = await command4.ExecuteReaderAsync())
                    {
                        if (await reader1.ReadAsync())
                        {
                            if (reader1.GetInt32(0) > 2 && reader1.GetDateTime(1) > DateTime.UtcNow)
                            {
                                throw new AppError(429, $"این ایمیل موقتا مسدود شده است. {reader1.GetDateTime(1)} بعد دوباره امتحان کنید");
                            }
                        }
                    }
                }
                await using (NpgsqlCommand command5 = new NpgsqlCommand("UPDATE emailverifing SET verify_attempts = verify_attempts + 1, ban_until = CASE WHEN verify_attempts > 2 THEN NOW() + INTERVAL '10 minutes' ELSE NOW() END, code_hash = @code WHERE email = @email", connection, transaction))
                {
                    command5.Parameters.AddWithValue("email", emailVeify.Email);
                    command5.Parameters.AddWithValue("code", BCrypt.Net.BCrypt.HashPassword(Code));

                    int isChanged = await command5.ExecuteNonQueryAsync();

                    if (isChanged == 0)
                    {
                        throw new AppError(500, "مشکلی پیش امد. دوباره امتحان کنید");
                    }
                }
                
            }
            await _sendMail.SendEmail(emailVeify.Email, Code);
            await transaction.CommitAsync();
            return true;

        }
        catch (AppError Error)
        {
            await transaction.RollbackAsync();
            _logger.LogWarning(
                Error,
                "Verify mail error"
            );
            throw;
        }
        catch (Exception Error)
        {
            await transaction.RollbackAsync();
            _logger.LogError(
                Error, 
                "Somthing went wrong to verify mail"
            );
            throw;
        }
    }
    public async Task<string> VerifyCode(VerifyCode verifyCode)
    {
        await using NpgsqlConnection connection = _dbconnection.CreateDatabaseConnection();
        
        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync();

        try
        {
            await connection.OpenAsync();

            await using (NpgsqlCommand command1 = new NpgsqlCommand("SELECT send_count, laste_send_at FROM emailverifing WHERE email = @email", connection, transaction))
            {
                command1.Parameters.AddWithValue("email", verifyCode.Email);

                await using (NpgsqlDataReader reader1 = await command1.ExecuteReaderAsync())
                {
                    if (await reader1.ReadAsync())
                    {
                        if (reader1.GetInt32(0) > 3 && reader1.GetDateTime(1) > DateTime.UtcNow) 
                        {
                            throw new AppError(429, "این کد به دلیل درخواست های زیاد منقضی شده است");
                        }
                    }
                    else
                    {
                        throw new AppError(403, "ابتدا کد را دریافت کنید");
                    }
                }
            }
            await using (NpgsqlCommand command2 = new NpgsqlCommand("UPDATE emailverifing SET send_count = send_count + 1, laste_send_at = CASE WHEN send_count > 3 THEN NOW() + INTERVAL '10 minutes' ELSE NOW() WHERE email = @email RETURNING code_hash, expires_time", connection, transaction))
            {
                command2.Parameters.AddWithValue("email", verifyCode.Email);

                await using (NpgsqlDataReader reader1 = await command2.ExecuteReaderAsync())
                {
                    if (await reader1.ReadAsync())
                    {
                        if (reader1.GetDateTime(1) > DateTime.UtcNow)
                        {
                            await transaction.CommitAsync();
                            return "کد نامعتبر است. دوباره اقدام به دریافت کد کنید";
                        }
                        if (!BCrypt.Net.BCrypt.Verify(reader1.GetString(0), verifyCode.Code))
                        {
                            await transaction.CommitAsync();
                            return "کد اشتباه است";
                        }
                    }
                }
            }
            await using (NpgsqlCommand command3 = new NpgsqlCommand("UPDATE emailverifing SET is_code_correct = true WHERE email = @email", connection, transaction))
            {
                command3.Parameters.AddWithValue("email", verifyCode.Email);

                int isChanged = await command3.ExecuteNonQueryAsync();
                if (isChanged == 0)
                {
                    throw new AppError(500, "مشکلی پیش امد. دوباره امتحان کنید");
                }
            }
            await transaction.CommitAsync();
            return "کد صحیح است";
        }
        catch (AppError Error)
        {
            await transaction.RollbackAsync();
            _logger.LogWarning(
                Error,
                "Verify mail code error"
            );
            throw;
        }
        catch (Exception Error)
        {
            await transaction.RollbackAsync();
            _logger.LogError(
                Error,
                "Somthing went wrong. please try later"
            );
            throw;
        }
    }
    

    public async Task<SignupReturning> Signup(SignupDto signupDto)
    {
        await using NpgsqlConnection connection = _dbconnection.CreateDatabaseConnection();
        await connection.OpenAsync();

        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync();
        try
        {
            await using (NpgsqlCommand command = new NpgsqlCommand("SELECT 1 FROM users WHERE email = @email FOR UPDATE", connection, transaction))
            {
                command.Parameters.AddWithValue("email", signupDto.email);

                Object? isUserFound = await command.ExecuteScalarAsync();

                if (isUserFound != null)
                {
                    throw new AppError(409, "متاسفانه با این ایمیل اکنون ثبت نام شد");
                }
            }

            await using (NpgsqlCommand command1 = new NpgsqlCommand("SELECT is_code_correct FROM emailverifing WHERE email = @email", connection, transaction))
            {
                command1.Parameters.AddWithValue("email", signupDto.email);

                Object? correct_code = await command1.ExecuteScalarAsync();

                if (correct_code == null || correct_code == DBNull.Value || Convert.ToBoolean(correct_code) != true)
                {
                    throw new AppError(500, "ابتدا کد را وارد کنید");
                }
            }
            await using (NpgsqlCommand command2 = new NpgsqlCommand("DELETE FROM emailverifing WHERE email = @email", connection, transaction))
            {
                command2.Parameters.AddWithValue("email", signupDto.email);

                int isChanged = await command2.ExecuteNonQueryAsync();

                if (isChanged == 0)
                {
                    throw new AppError(500, "مشکلی پیش امد. دوباره امتحان کنید");
                }
            }
            long UserId = 0;
            await using (NpgsqlCommand command3 = new NpgsqlCommand("INSERT INTO users(fullname, email, password_hash, number, user_type, address) VALUES(@fullname, @email, @password_hash, @number, @user_type, @address) RETURNING id", connection, transaction))
            {
                command3.Parameters.AddWithValue("fullname", signupDto.fullname);
                command3.Parameters.AddWithValue("email", signupDto.email);
                command3.Parameters.AddWithValue("password_hash", BCrypt.Net.BCrypt.HashPassword(signupDto.password));
                command3.Parameters.AddWithValue("number", signupDto.number);
                command3.Parameters.AddWithValue("user_type", signupDto.user_type);
                command3.Parameters.AddWithValue("address", signupDto.address);

                Object? isAdd = await command3.ExecuteScalarAsync();

                if (isAdd == null)
                {
                    throw new AppError(500, "مشکلی پیش امد. دوباره امتحان کنید");
                }
                UserId = Convert.ToInt64(isAdd);
            }

            string AccessToken = _token.CreateAccessToken(UserId);
            string RefreshToken = _token.CreateRefreshToken();

            await using (NpgsqlCommand command4 = new NpgsqlCommand("INSERT INTO refreshtokens(userid, refreshtoken_hash, expires) VALUES(@userid, @refreshtoken_hash, NOW() + INTERVAL '14 days')", connection, transaction))
            {
                command4.Parameters.AddWithValue("userid", UserId);
                command4.Parameters.AddWithValue("refreshtoken_hash", Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(RefreshToken))));

                int IsAdd = await command4.ExecuteNonQueryAsync();

                if (IsAdd == 0)
                {
                    throw new AppError(500, "مشکلی پیش امد. دوباره امتحان کنید");
                }
            }
            await transaction.CommitAsync();

            return new SignupReturning
            {
                AccessToken = AccessToken,
                RefreshToken = RefreshToken,
                Message = "ثبت نام شما با موفقیت انجام شد"
            };
        }
        catch (AppError Error)
        {
            await transaction.RollbackAsync();
            _logger.LogWarning(Error, "App error to signup");
            throw;
        }
        catch (Exception Error)
        {
            await transaction.RollbackAsync();
            _logger.LogError(Error, "important Error to signup");
            throw;
        }
    }
    public async Task<LoginReturningDto> Login(LoginDto loginDto)
    {
        await using NpgsqlConnection connection = _dbconnection.CreateDatabaseConnection();
        await connection.OpenAsync();

        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync();

        try
        {
            long UserId = 0;
            await using (NpgsqlCommand command1 = new NpgsqlCommand("SELECT id, password_hash FROM users WHERE email = @email", connection, transaction))
            {
                command1.Parameters.AddWithValue("email", loginDto.Email);

                await using (NpgsqlDataReader reader1 = await command1.ExecuteReaderAsync())
                {
                    if (await reader1.ReadAsync())
                    {
                        if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, reader1.GetString(1)))
                        {
                            throw new AppError(401, "ایمیل یا پسسورد اشتباه است");
                        }
                        UserId = reader1.GetInt64(0);
                    }
                }
            }
            if (UserId == 0)
            {
                throw new AppError(401, "ایمیل یا پسسورد اشتباه است");
            }
            await using (NpgsqlCommand command2 = new NpgsqlCommand("SELECT EXISTS (SELECT 1 FROM ban WHERE user_id = @userid AND (final_ban  = TRUE))", connection, transaction))
            {
                command2.Parameters.AddWithValue("userid", UserId);
                
                if (Convert.ToBoolean(await command2.ExecuteScalarAsync()))
                {
                    throw new AppError(403, "اکانت شما مسدود شده است");
                }
            }
            string AccessToken = _token.CreateAccessToken(UserId);
            string RefreshToken = _token.CreateRefreshToken();
            await using (NpgsqlCommand command3 = new NpgsqlCommand("INSERT INTO refreshtokens(userid, refreshtoken_hash, expires) VALUES(@userid, @refreshtoken_hash, NOW() + INTERVAL '14 days')", connection, transaction))
            {
                command3.Parameters.AddWithValue("userid", UserId);
                command3.Parameters.AddWithValue("refreshtoken_hash", Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(RefreshToken))));

                int isChanged = await command3.ExecuteNonQueryAsync();

                if (isChanged == 0)
                {
                    throw new AppError(500, "مشکلی پیش امد. دوباره امتحان کنید");
                }
            }
            await transaction.CommitAsync();
            return new LoginReturningDto
            {
                AccessToken = AccessToken,
                RefreshToken = RefreshToken,
                Message = "دخول با موفقیت انجام شد"
            };
        }
        catch (AppError Error)
        {
            await transaction.RollbackAsync();
            _logger.LogWarning(Error, "App error during runing app");
            throw;
        }
        catch (Exception Error)
        {
            await transaction.RollbackAsync();
            _logger.LogError(Error, "Error during login");
            throw;
        }
    }
    public async Task<ProfileReturningDto> Profile(int UserId)
    {
        await using NpgsqlConnection connection = _dbconnection.CreateDatabaseConnection();

        await connection.OpenAsync();

        try
        {
            await using (NpgsqlCommand command1 = new NpgsqlCommand("SELECT EXISTS(SELECT 1 FROM ban WHERE user_id = @userid AND final_ban = TRUE)", connection))
            {
                command1.Parameters.AddWithValue("userid", UserId);

                if ((bool)(await command1.ExecuteScalarAsync())!)
                {
                    throw new AppError(403, "اکانت شما مسدود شده است");
                }
            }

            string FullName = string.Empty;
            string Email = string.Empty;
            string Number = string.Empty;
            string User_type = string.Empty;
            string? Address = string.Empty;

            await using (NpgsqlCommand command2 = new NpgsqlCommand("SELECT fullname, email, number, user_type, address FROM users WHERE id = @id", connection))
            {
                command2.Parameters.AddWithValue("id", UserId);

                await using (NpgsqlDataReader reader1 = await command2.ExecuteReaderAsync())
                {
                    if (await reader1.ReadAsync())
                    {
                        FullName = reader1.GetString(0);
                        Email = reader1.GetString(1);
                        Number = reader1.GetString(2);
                        User_type = reader1.GetString(3);
                        Address = reader1.IsDBNull(4) ? null : reader1.GetString(4);
                    }
                    else
                    {
                        throw new AppError(404, "کاربری با این مشخصات یافت نشد");
                    }
                }
            }
            return new ProfileReturningDto
            {
                fullname = FullName,
                Email = Email,
                Number = Number,
                User_type = User_type,
                Address = Address ?? ""
            };
        }
        catch (AppError Error)
        {
            _logger.LogWarning(Error, "Error to get profile from user");
            throw;
        }
        catch (Exception Error)
        {
            _logger.LogError(Error, "Error to get profile");
            throw;
        }
    }
    public async Task<bool> DeleteUser(int UserId)
    {
        await using NpgsqlConnection connection = _dbconnection.CreateDatabaseConnection();

        await connection.OpenAsync();

        try
        {
            await using (NpgsqlCommand command1 = new NpgsqlCommand("SELECT EXISTS(SELECT 1 FROM ban WHERE user_id = @userid)", connection))
            {
                command1.Parameters.AddWithValue("userid", UserId);

                if ((bool)(await command1.ExecuteScalarAsync())!)
                {
                    throw new AppError(403, "این اکانت به علت مسدود شدن نمی تواند حذف شود");
                }
            }
            await using (NpgsqlCommand command2 = new NpgsqlCommand("DELETE FROM users WHERE id = @id", connection))
            {
                command2.Parameters.AddWithValue("id", UserId);

                int isDeleted = await command2.ExecuteNonQueryAsync();

                if (isDeleted == 0)
                {
                    throw new AppError(500, "مشکلی پیش امد. دوباره امتحان کنید");
                }
            }
            return true;
        }
        catch (AppError Error)
        {
            _logger.LogWarning(Error, "Error to get profile from user");
            throw;
        }
        catch (Exception Error)
        {
            _logger.LogError(Error, "Error to get profile");
            throw;
        }




    }






}









