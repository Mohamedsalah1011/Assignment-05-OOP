namespace Authentication_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IAuthenticationService authService = new BasicAuthenticationService();

            Console.WriteLine("Authenticate alice / pass123:");
            Console.WriteLine(authService.AuthenticateUser("alice", "pass123")); 

            Console.WriteLine("Authorize alice as Admin:");
            Console.WriteLine(authService.AuthorizeUser("alice", "Admin")); 

            Console.WriteLine("Wrong password:");
            Console.WriteLine(authService.AuthenticateUser("bob", "wrong")); 

            Console.WriteLine("Authorize bob as Admin (should be false):");
            Console.WriteLine(authService.AuthorizeUser("bob", "Admin"));
        }
    }
}
