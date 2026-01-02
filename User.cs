
namespace electronics_store
{
    public struct User
    {
        public string Email;
        public string PasswordHash;
        public int Id;

        public string ToCsv()
        {
            return $"{Id},{Email},{PasswordHash}";
        }
    }
}