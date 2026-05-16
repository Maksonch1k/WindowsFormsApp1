using System;
using System.Xml.Serialization;

namespace WindowsFormsApp1.Models
{
    [Serializable]
    public class AgriTask
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Title { get; set; }

        public string Field { get; set; }

        public string AssignedTo { get; set; }

        public DateTime Date { get; set; }

        public string Status { get; set; }

        public string Notes { get; set; }
    }
}