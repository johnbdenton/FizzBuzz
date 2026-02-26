## Interview Assessment code writing

Part 1

Write a program that prints the numbers from 1 to 100.

1. But for multiples of three print “Fizz” instead of the number and for the multiples of five print “Buzz”.

2. For numbers which are multiples of both three and five print “FizzBuzz”.
Next, provide the SQL to create a table to handle the FizzBuzz results. The table should include a unique ID column and a results column.

Then provide the SQL to a stored procedure to store the results of the Fizz, Buzz or FizzBuzz in the table using a stored procedure.

Finally, create a function called by the FizzBuzz program to execute the stored procedure by passing in the results to a stored procedure.


### Execution

Table creation schema and SP schema is contained in db-schema.js file.

1. Run these commands in terminal commandline:
    - npm install
    - npm run db-schema
    - dotnet restore
    - dotnet run