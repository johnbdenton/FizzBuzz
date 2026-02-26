import db from "./db.js";

// recommended to add to table: ,createDate DATETIME DEFAULT CURRENT_TIMESTAMP
const sqlTable = `
    BEGIN;

    CREATE TABLE IF NOT EXISTS FizzBuzz (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        results TEXT
    );

    COMMIT;
`;

const sqlSP = `
    CREATE PROCEDURE InsertFizzBuzz (
        IN inputJson JSON
    )
    BEGIN
        Insert Into FizzBuzz(results)
            Select t.text
            From JSON_TABLE(
                inputJson,
                "$[*]" COLUMNS(
                    text VARCHAR(10) PATH "$.text"
            ) AS t;
    END;
`;

try {
    db.exec(sqlTable);
    //db.exec(sqlSP);
    console.log("schema created");
}
catch (e) {
    console.error(e);
}