using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PROG7312_MunicipalServices.Models;

namespace PROG7312_MunicipalServices.Data
{
    public static class IssueRepository
    {
        private static readonly IssueLinkedList _issues = new IssueLinkedList();

        public static void Add(Issue issue) => _issues.Add(issue);

        public static int Count => _issues.Count;

        public static IssueLinkedList Issues => _issues;
    }
    

}
