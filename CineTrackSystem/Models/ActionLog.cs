using System;
namespace CineTrackSystem.Models
{
    public class ActionLog
    {
        public int ActionID { get; set; }   
        public int AdminUserID { get; set; } 
        public string ActionType { get; set; }
        public string ActionDetails { get; set; }
        public DateTime ActionDate { get; set; } = DateTime.Now;
    }
}