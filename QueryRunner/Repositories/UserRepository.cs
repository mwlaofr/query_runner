using Npgsql;

public class UserRepository
{
    private readonly DatabaseService _dbService;

    public UserRepository(DatabaseService dbService)
    {
        _dbService = dbService;
    }

    //add novo user
    public void AddUser(User user)
    {
        using (var connection = _dbService.GetConnection())
        {
            var parameters = new Dictionary<string, object>
        {
            { "p_name", user.Name },
            { "p_email", user.Email },
            { "p_password_hash", user.PasswordHash }
        };

            _dbService.ExecuteNonQueryProcedure("sp_add_user", parameters);
        }
    }


    //validar login
    public User? Authenticate(string email, string password)
    {
        var user = GetByEmail(email);
        if (user != null && PasswordHasher.VerifyPassword(password, user.PasswordHash))
            return user;

        return null;
    }

    //retornar dados do usuario por email
    public User? GetByEmail(string email)
    {
        using (var connection = _dbService.GetConnection())
        {
            var parameters = new Dictionary<string, object>
        {
            { "p_email", email }
        };

            var result = _dbService.ExecuteFunction("sp_get_user_by_email", parameters);

            if (result.Rows.Count > 0)
            {
                var row = result.Rows[0];
                return new User
                {
                    Id = Convert.ToInt32(row["o_id"]),
                    Name = row["o_name"].ToString(),
                    Email = row["o_email"].ToString(),
                    PasswordHash = row["o_password_hash"].ToString()
                };
            }
        }

        return null;
    }

    public User? GetById(int id)
    {
        using (var connection = _dbService.GetConnection())
        {
            var parameters = new Dictionary<string, object>
        {
            { "p_id", id }
        };

            var result = _dbService.ExecuteFunction("sp_get_user_by_id", parameters);

            if (result.Rows.Count > 0)
            {
                var row = result.Rows[0];
                return new User
                {
                    Id = Convert.ToInt32(row["o_id"]),
                    Name = row["o_name"].ToString(),
                    Email = row["o_email"].ToString(),
                    PasswordHash = row["o_password_hash"].ToString()
                };
            }
        }

        return null;
    }
}
