Here total three versions of DataAccess.cs to understand different approaches to database connectivity. 
DataAccess_AutoDispose.cs uses "using" for automatic disposal and parameterized queries, 
DataAccess_ManualDispose.cs manually opens, closes, and disposes objects while also using parameters, 
and DataAccess_Insecure.cs builds queries via string concatenation, which is vulnerable to SQL injection. 
All three perform the same function but highlight resource management and security differences for learning purposes.


Insecured version :
	string query = "SELECT * FROM Users WHERE Username = '" + username + "' AND Password = '" + password + "'";
	
	Username : ' OR '1'='1
	Password : ' OR '1'='1
	
	then the query during execution : 
		SELECT * FROM Users WHERE Username = '' OR '1'='1' AND Password = '' OR '1'='1';
		
	'1'='1' is always true, so the WHERE clause matches all rows.
	Login succeeds as long as there’s any user in the table.

Secured version :
	string query = "SELECT * FROM Users WHERE Username = @username AND Password = @password";
	
	Now parameters are used :
		SqlParameter[] parameters = new SqlParameter[2];
		parameters[0] = new SqlParameter("@username", username);
		parameters[1] = new SqlParameter("@password", password);
	
	Username : ' OR '1'='1
	Password : ' OR '1'='1
	
	Then parameters are added safely:
		@username = "' OR '1'='1" (stored as a literal string, not SQL code)
		@password = "' OR '1'='1"
	
	then the query during execution :
		SELECT * FROM Users WHERE Username = ''' OR ''1''=''1' AND Password = ''' OR ''1''=''1';
	
	User input is treated as literal values, so SQL injection cannot bypass login.
