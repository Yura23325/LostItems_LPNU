namespace LPNU_LostAndFound.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string UserEmail { get; set; }
        public string UserPassword { get; set; }
        public int NumOfFoundedItems { get; set; }
        public int NumOfLostedItems { get; set; }
        public string UserStatus { get; set; }
    }
}
