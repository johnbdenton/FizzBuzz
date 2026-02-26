using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace FizzBuzz
{
    public class Repository
    {
        public Repository()
        {
        }

        public bool InsertFizzBuzz(string jsonString)
        {
            // Create MySql Connection from connection string (Env Variable).

            // Create MySql Command of type StoredProcedure

            // Add jsonArray as parameter

            // Call command.ExecuteNonQuery for SP named: InsertFizzBuzz

            // Check If return rowcount > 0, then success is:
            return true;
        }
    }
}