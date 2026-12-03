using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using MailSender.Model;

namespace MailSender.Services
{

    //Toplam kayıt sayısını hesaplamalı
    //Toplam sayfa sayısını hesaplamalı
    //Skip Take()
    public class PaginationService
    {

        public async Task<PaginatedResult<T>> CalculatePagination<T>(IQueryable<T> paginationQuery, int pageNumber, int pageSize)
        {

            //sınır kontrolleri 
            if (pageNumber <= 0 || pageSize <= 0)
            {
                pageNumber = Math.Max(1, pageNumber);
                pageSize = Math.Max(1, pageSize);
            }

            int totalRecords = await paginationQuery.CountAsync();
            if (totalRecords == 0)
            {
                return new PaginatedResult<T>(new List<T>(), 0, 0, 1, pageSize);
            }
            int totalPageNumber = Math.Max(1, (int)Math.Ceiling((double)totalRecords / pageSize));
            if (pageNumber > totalPageNumber)
            {
                pageNumber = totalPageNumber;
            }
            var paginatedList = await paginationQuery.Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize).ToListAsync();
            var paginatedResult = new PaginatedResult<T>(paginatedList, totalRecords, totalPageNumber, pageNumber, pageSize);

            return paginatedResult;
        }

    }
}