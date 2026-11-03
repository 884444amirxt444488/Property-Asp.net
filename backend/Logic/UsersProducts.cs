using Npgsql;
using Shop_project_cs.Dtos.UsersProductsDtos;


public class Users_Products
{
    private readonly DataBase db;
    private readonly VerifyFileService vs;
    private readonly IWebHostEnvironment webHostEnvironment;
    public Users_Products(DataBase db, VerifyFileService vs, IWebHostEnvironment webHostEnvironment)
    {
        this.db = db;
        this.vs = vs;
        this.webHostEnvironment = webHostEnvironment;
    }

    public async Task<UsersProductsOutPutsDto> Add_User_Product(int UserId, AddUserProductDto AddUP) 
    {
        await using NpgsqlConnection connection = db.CreateDbConnection();
        await connection.OpenAsync();

        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync();


        int ProductImageId;
        decimal Price;
        string Property_type;
        string Description;
        string Address;
        List<string> Photo_address = [];


        List<string> FailAddress = new();

        try
        {
            await using(NpgsqlCommand command1 = new NpgsqlCommand("INSERT INTO users_products(userid, price, property_type, description, address) VALUES(@userid, @price, @property_type, @description, @address) RETURNING id, price, property_type, description, address", connection, transaction))
            {
                command1.Parameters.AddWithValue("userid", UserId);
                command1.Parameters.AddWithValue("price", AddUP.Price);
                command1.Parameters.AddWithValue("property_type", AddUP.Property_type);
                command1.Parameters.AddWithValue("description", AddUP.Description);
                command1.Parameters.AddWithValue("address", AddUP.Address);

                await using(NpgsqlDataReader reader1 = await command1.ExecuteReaderAsync())
                {
                    if (!await reader1.ReadAsync())
                    {
                        throw new AppErr(500, "Somthing went wrong. please try again");
                    }
                    ProductImageId = reader1.GetInt32(0);
                    Price = reader1.GetDecimal(1);
                    Property_type = reader1.GetString(2);
                    Description = reader1.GetString(3);
                    Address = reader1.GetString(4);
                }
            }

            List<string> IsImagesValid = await vs.VerifyFile(ProductImageId ,AddUP.Photos, FailAddress);

            foreach(string IVS in IsImagesValid)
            {
                await using(NpgsqlCommand command2 = new NpgsqlCommand("INSERT INTO users_products_photos(users_products_id, photo_address) VALUES(@users_products_id, @photo_address) RETURNING photo_address", connection, transaction))
                {
                    command2.Parameters.AddWithValue("users_products_id", ProductImageId);
                    command2.Parameters.AddWithValue("photo_address", IVS);

                    Object? IsUpdated = await command2.ExecuteScalarAsync();

                    if (IsUpdated == null || IsUpdated == DBNull.Value)
                    {
                        throw new AppErr(500, "Somthing went wrong. please try again");
                    }

                    Photo_address.Add(IsUpdated.ToString()!);
                }
            }
            await transaction.CommitAsync();
            return new UsersProductsOutPutsDto()
            {
                Price = Price,
                Property_type = Property_type,
                Description = Description,
                Address = Address,
                Photo_address = Photo_address
            };
        }
        catch
        {
            await transaction.RollbackAsync();
            foreach (string path in FailAddress)
            {
                try
                {
                    if (File.Exists(path))
                    {
                        File.Delete(path);
                    }
                }
                catch (IOException IOE)
                {
                    Console.WriteLine($"Error from system: {IOE}");
                }
                catch (UnauthorizedAccessException Err)
                {
                    Console.WriteLine($"Access denied: {Err}");
                }
            }
            throw;
        }
    }

    public async Task<bool> Delete_User_product(int ProductId)
    {
        await using NpgsqlConnection connection = db.CreateDbConnection();
        await connection.OpenAsync();

        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync();

        List<string> Address = new();
        try
        {
            await using(NpgsqlCommand command1 = new NpgsqlCommand("SELECT photo_address FROM users_products_photos WHERE users_products_id = @id", connection, transaction))
            {
                command1.Parameters.AddWithValue("id", ProductId);

                await using(NpgsqlDataReader reader1 = await command1.ExecuteReaderAsync())
                {
                    while(await reader1.ReadAsync())
                    {
                        Address.Add(reader1.GetString(0));
                    }
                }
            }

            await using(NpgsqlCommand command2 = new NpgsqlCommand("DELETE FROM users_products WHERE id = @id", connection, transaction))
            {
                command2.Parameters.AddWithValue("id", ProductId);

                int IsDelete = await command2.ExecuteNonQueryAsync();

                if (IsDelete == 0)
                {
                    return true;
                }
            }
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }

        foreach (string file in Address)
        {
            string FileAddress = Path.Combine(
                webHostEnvironment.WebRootPath!,
                file.Replace('/', Path.DirectorySeparatorChar)
            );

            try
            {
                if (File.Exists(FileAddress))
                {
                    File.Delete(FileAddress);
                }
            }
            catch (IOException IOE)
            {
                Console.WriteLine($"Error to delete file from disk: {IOE}");
            }
            catch (UnauthorizedAccessException Err)
            {
                Console.WriteLine($"Access Denied: {Err}");
            }
        }
        return true;
    }






}



















