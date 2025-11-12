using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PROG7312_MunicipalServices.Models;

namespace PROG7312_MunicipalServices.Data
{
    public class IssueLinkedList
    {
        private IssueNode head;
        private int count;

        public void Add(Issue issue)
        {
            var newNode = new IssueNode(issue);
            if (head == null)
            {
                head = newNode;
            }
            else
            {
                IssueNode current = head;
                while (current.Next != null)
                    current = current.Next;
                current.Next = newNode;
            }
            count++;
        }

        public int Count => count;

        // Optional: enumerate all issues
        public IEnumerable<Issue> GetAll()
        {
            IssueNode current = head;
            while (current != null)
            {
                yield return current.Data;
                current = current.Next;
            }
        }
    }
    

}
