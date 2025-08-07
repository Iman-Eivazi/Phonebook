using Contacts.Interfaces;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Contacts.Repositories
{
    internal class Contact : IContact
    {
        // Database connection settings
        private static string _connectionString = "Data Source=.;Initial Catalog=PhoneBookDB;Integrated Security=True;";
        private const string ContactsTableName = "Contacts";

        public bool AddNewContact(string firstName, string lastName, string number,
                         string nickName, string email, byte[] photo,
                         string groups, string isFavourite, string note)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                try
                {
                    string insertQuery = $@"INSERT INTO {ContactsTableName} 
                                        (FirstName, LastName, PhoneNumber, NickName, Email, 
                                        Photo, ContactGroup, IsFavorite, Note) 
                                        VALUES 
                                        (@FirstName, @LastName, @PhoneNumber, @NickName, @Email, 
                                        @Photo, @ContactGroup, @IsFavorite, @Note)";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, connection))
                    {
                        // NOT optional inputs
                        cmd.Parameters.AddWithValue("@FirstName", firstName);
                        cmd.Parameters.AddWithValue("@PhoneNumber", number);

                        // Optional inputs
                        cmd.Parameters.AddWithValue("@LastName", string.IsNullOrEmpty(lastName)
                            ? DBNull.Value : (object)lastName);

                        cmd.Parameters.AddWithValue("@NickName", string.IsNullOrEmpty(nickName)
                            ? DBNull.Value : (object)nickName);

                        cmd.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(email)
                            ? DBNull.Value : (object)email);

                        // Photo
                        if (photo == null)
                            cmd.Parameters.Add("@Photo", SqlDbType.VarBinary).Value = DBNull.Value;
                        else
                            cmd.Parameters.Add("@Photo", SqlDbType.VarBinary).Value = photo;

                        cmd.Parameters.AddWithValue("@ContactGroup", groups);

                        // Favorite (Convaert string to bool)
                        bool isFav = isFavourite == "true";
                        cmd.Parameters.AddWithValue("@IsFavorite", isFav);

                        cmd.Parameters.AddWithValue("@Note", string.IsNullOrEmpty(note)
                            ? DBNull.Value : (object)note);

                        connection.Open();

                        int rowsAffected = cmd.ExecuteNonQuery();

                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error adding contact: {ex.Message}",
                                    "Database Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);

                    return false;
                }
            }
        }

        public bool DeleteSelectedContact(int id)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                try
                {
                    string deleteQuery = $"DELETE FROM {ContactsTableName} WHERE Id = @ContactId";

                    using (SqlCommand cmd = new SqlCommand(deleteQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@ContactId", id);
                        connection.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting contact: {ex.Message}",
                                    "Database Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);

                    return false;
                }
            }
        }

        public DataTable GetAllContacts()
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string readQuery = $"SELECT Id, FirstName, LastName, PhoneNumber FROM {ContactsTableName};";

                SqlDataAdapter adapter = new SqlDataAdapter(readQuery, connection);

                DataTable contactData = new DataTable();

                try
                {
                    adapter.Fill(contactData);

                    return contactData;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading contacts: {ex.Message}",
                                    "Database Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);

                    return new DataTable();
                }
            }
        }

        public DataTable GetSelectedContact(int Id)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string readQuery = $"SELECT * FROM {ContactsTableName} WHERE Id = @Id";

                SqlDataAdapter adapter = new SqlDataAdapter(readQuery, connection);

                adapter.SelectCommand.Parameters.AddWithValue("@Id", Id);

                DataTable data = new DataTable();

                try
                {
                    adapter.Fill(data);

                    return data;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading contact: {ex.Message}",
                                    "Failed",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);

                    return new DataTable();
                }
            }
        }

        public DataTable SearchedContact(string parameter)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string searchQuery = $@"SELECT Id, FirstName, LastName, PhoneNumber 
                                        FROM {ContactsTableName} 
                                        WHERE FirstName LIKE @Parameter 
                                           OR LastName LIKE @Parameter 
                                           OR Email LIKE @Parameter 
                                           OR Note LIKE @Parameter 
                                           OR NickName LIKE @Parameter 
                                           OR PhoneNumber LIKE @Parameter;";

                SqlDataAdapter adapter = new SqlDataAdapter(searchQuery, connection);

                adapter.SelectCommand.Parameters.AddWithValue("@Parameter", $"%{parameter}%");

                DataTable contactData = new DataTable();

                try
                {
                    adapter.Fill(contactData);

                    return contactData;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error searching contacts: {ex.Message}",
                                    "Database Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);

                    return new DataTable();
                }
            }
        }

        public bool UpdateContact(int id, string firstName, string lastName, string number,
                                 string nickName, string email, byte[] photo,
                                 string groups, string isFavourite, string note)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                try
                {
                    string query = $@"UPDATE {ContactsTableName} 
                                     SET 
                                         FirstName = @FirstName, 
                                         LastName = @LastName, 
                                         PhoneNumber = @PhoneNumber, 
                                         NickName = @NickName, 
                                         Email = @Email, 
                                         Photo = @Photo, 
                                         ContactGroup = @ContactGroup, 
                                         IsFavorite = @IsFavorite, 
                                         Note = @Note 
                                     WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.Parameters.AddWithValue("@FirstName", firstName);
                        cmd.Parameters.AddWithValue("@LastName", string.IsNullOrEmpty(lastName)
                            ? DBNull.Value : (object)lastName);
                        cmd.Parameters.AddWithValue("@PhoneNumber", number);
                        cmd.Parameters.AddWithValue("@NickName", string.IsNullOrEmpty(nickName)
                            ? DBNull.Value : (object)nickName);
                        cmd.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(email)
                            ? DBNull.Value : (object)email);

                        if (photo == null)
                            cmd.Parameters.Add("@Photo", SqlDbType.VarBinary).Value = DBNull.Value;
                        else
                            cmd.Parameters.Add("@Photo", SqlDbType.VarBinary).Value = photo;

                        cmd.Parameters.AddWithValue("@ContactGroup", groups);

                        bool isFav = isFavourite == "true";
                        cmd.Parameters.AddWithValue("@IsFavorite", isFav);

                        cmd.Parameters.AddWithValue("@Note", string.IsNullOrEmpty(note)
                            ? DBNull.Value : (object)note);

                        connection.Open();

                        int rowsAffected = cmd.ExecuteNonQuery();

                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error updating contact: {ex.Message}",
                                    "Database Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);

                    return false;
                }
            }
        }
    }
}