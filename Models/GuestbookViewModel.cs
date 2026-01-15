namespace GuestBook._2._0.Models
{
    public class GuestbookViewModel
    {
        // This will hold the list of messages to show in the feed
        public List<GuestbookEntry> Entries { get; set; } = new List<GuestbookEntry>();

        // This will hold the data from the form when a user types a new message
        public GuestbookEntry NewEntry { get; set; } = new GuestbookEntry();
    }
}