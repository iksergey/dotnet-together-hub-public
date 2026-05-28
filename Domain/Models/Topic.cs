using Domain.Adstractions;
using Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models
{
    public class Topic : Entity<TopicId>
    {
        public string Title { get; set; } = default!;
        public DateTime? EventStart { get; set; } = default!;
        public string Summary { get; set; } = default!;
        public string TopicType { get; set; } = default!;
        public Location Location { get; set; } = default!;


        public static Topic Create(TopicId id, string title, DateTime eventStart,
            string summary, string topicType, Location location)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(title);
            ArgumentException.ThrowIfNullOrWhiteSpace(summary);
            ArgumentException.ThrowIfNullOrWhiteSpace(topicType);

            Topic topic = new()
            {
                Id = id,
                Title = title,
                EventStart = eventStart,
                Summary = summary,
                TopicType = topicType,
            };
            return topic;
        }

    }
}
