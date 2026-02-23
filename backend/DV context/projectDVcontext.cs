using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace backend.DVcontext
{
    public class projectDVcontext: DbContext
    {
        public projectDVcontext(DbContextOptions<projectDVcontext> options)
        :base(options)
        {
            
        }
    }

    
}