using System.Collections.Generic;

namespace Module6Assignment.Models
{
    public class ContactGroup : List<AppContact>
    {
        public string GroupName { get; private set; }

        public ContactGroup(string groupName, List<AppContact> contacts) : base(contacts)
        {
            GroupName = groupName;
        }
    }
}