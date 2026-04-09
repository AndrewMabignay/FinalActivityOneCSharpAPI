using FinalActivityOne.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using static FinalActivityOne.Models.Model;

namespace FinalActivityOne.Controllers
{
    [RoutePrefix("api/books")]
    public class BookController : ApiController
    {
        private DapperTransaction _dp = new DapperTransaction();

        [HttpGet]
        // GET: api/books
        [Route("")] // api/books
        public List<Book> GetBookList()
        { 
            return _dp.GetBookList();
        }

        [HttpGet]
        // GET: api/books/search/{book_id}
        [Route("search/{book_id}")]
        public IHttpActionResult GetByBoodId(int book_id)
        {
            if (book_id <= 0)
            {
                return BadRequest("Invalid Book ID");
            }

            var book = _dp.GetBookByBookId(book_id);

            if (book == null)
            {
                return NotFound();
            }

            return Ok(book);
        }

        [HttpPost]
        // POST: api/books
        [Route("")] // api/books
        public IHttpActionResult CreateBook(Book book)
        {
            if (book == null)
            {
                return BadRequest("Book data is null.");
            }

            // CHECK: BOOK_ID NOT NULL NULL
            if (book.book_id <= 0)
            {
                return BadRequest("Book ID is required");
            }

            // CHECK: NAME AND DESCRIPTION NOT NULL
            if (string.IsNullOrWhiteSpace(book.name)) 
            {
                return BadRequest("Book name is required.");
            }

            if (string.IsNullOrWhiteSpace(book.description))
            {
                return BadRequest("Book description is required.");
            }

            // CHECK: DUPLICATE BOOK_ID
            if (_dp.BookIdExists(book.book_id))
            {
                return BadRequest("Book ID already exists.");
            }

            int newId = _dp.InsertBook(book);

            if (newId <= 0)
            {
                return BadRequest("Insert Failed");
            }

            book.id = newId; // ACTUAL ID

            return Ok(new 
            { 
                message = "Book created successfully",
                data = book,
            });
        }

        [HttpPut]
        // PUT: api/books/{bookId}
        [Route("{id}")] // api/books/{bookId}
        public IHttpActionResult UpdateBook(int id, Book book)
        {
            if (id <= 0)
                return BadRequest("Invalid ID.");

            if (book == null)
                return BadRequest("Invalid data.");


            // CHECK: BOOK ID, NAME AND DESCRIPTION NOT NULL
            if (book.book_id <= 0)
                return BadRequest("Book ID is required.");

            if (string.IsNullOrWhiteSpace(book.name))
                return BadRequest("Book name is required.");

            if (string.IsNullOrWhiteSpace(book.description))
                return BadRequest("Book description is required.");

            // CHECK: EXISTING
            if (!_dp.BookExists(id))
                return NotFound();

            // CHECK: DUPLICATE book_id 
            if (_dp.BookIdExists(book.book_id))
            {
                var existing = _dp.GetBookByBookId(book.book_id);

                // check IF BOOK ID ALREADY EXISTS 
                if (existing.id != id)
                {
                    return BadRequest("Book ID already exists.");
                }
            }

            book.id = id;

            bool isUpdated = _dp.UpdateBook(book);

            if (!isUpdated)
            {
                return BadRequest("Update Failed or Book not found");
            }

            return Ok(new 
            { 
                message = "Book updated successfully",
                data = book,
            });
        }

        [HttpDelete]
        // DELETE: api/booksz/{id}
        [Route("{id}")] // api/books/{id}
        public IHttpActionResult DeleteBook(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid ID");
            }

            bool isDeleted = _dp.DeleteBook(id);

            if (!isDeleted)
            {
                return NotFound(); 
            }

            return Ok(new 
            { 
                message = "Book deleted successfully",
                data = new { id = id },
            }); 
        }

        
    }
}
