using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using static FinalActivityOne.Models.Model;

namespace FinalActivityOne.Classes
{
    public class DapperTransaction : Config
    {
        private string cn;
        private string query;

        public DapperTransaction()
        {
            cn = GetConnectionString();
        }

        // DISPLAY BOOK LIST
        public List<Book> GetBookList()
        {
            using (var connection = new SqlConnection(cn))
            { 
                string query = "SELECT * FROM books";
                var books = connection.Query<Book>(query).AsList();

                return books;
            }
        }

        // INSERT BOOK LIST
        public int InsertBook(Book book)
        {
            using (IDbConnection db = new SqlConnection(cn))
            {
                string query = "INSERT INTO books (book_id, name, description) VALUES (@book_id, @name, @description); SELECT CAST(SCOPE_IDENTITY() AS int);";
                
                int insertId = db.ExecuteScalar<int>(query, book);

                return insertId;
            }
        }

        // UPDATE BOOK LIST
        public bool UpdateBook(Book book)
        {
            using (IDbConnection db = new SqlConnection(cn))
            {
                string query = "UPDATE books SET name = @name, description = @description, book_id = @book_id WHERE id = @id";

                int rowsAffected = db.Execute(query, book);

                return rowsAffected > 0;
            }
        }


        // DELETE BOOK LIST
        public bool DeleteBook(int id)
        {
            using (IDbConnection db = new SqlConnection(cn))
            {
                string query = "DELETE FROM books WHERE id = @id";

                int rowsAffected = db.Execute(query, new { id });

                return rowsAffected > 0;
            }
        }

        // BOOK ID EXISTS
        public bool BookIdExists(int bookId)
        {
            using (IDbConnection db = new SqlConnection(cn))
            {
                string query = "SELECT COUNT(1) FROM books WHERE book_id = @book_id";
                return db.ExecuteScalar<int>(query, new { book_id = bookId }) > 0;
            }
        }

        // BOOK COUNT EXISTS
        public bool BookExists(int id)
        {
            using (IDbConnection db = new SqlConnection(cn))
            {
                string query = "SELECT COUNT(1) FROM books WHERE id = @id";
                return db.ExecuteScalar<int>(query, new { id }) > 0;
            }
        }

        // GET BOOK BY BOOK_ID
        public Book GetBookByBookId(int bookId)
        {
            using (IDbConnection db = new SqlConnection(cn))
            {
                string query = "SELECT * FROM books WHERE book_id = @book_id";

                return db.QueryFirstOrDefault<Book>(query, new { book_id = bookId });
            }
        }
    }
}