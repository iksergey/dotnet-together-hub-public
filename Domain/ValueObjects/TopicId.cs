using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.ValueObjects
{
    public record  TopicId
    {
        public Guid Value {  get; }

        private TopicId(Guid value)
        {
            Value = value;
        }

        public static TopicId Of(Guid value)
        {
            if (value == Guid.Empty)
            {
                throw new DomainExceptions("TopicId не может быть пустым");
            }
            return new TopicId(value);
        }
    }
}
