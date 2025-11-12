using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PROG7312_MunicipalServices.Models;

namespace PROG7312_MunicipalServices.Data
{
    public class BinarySearchTree
    {
        private class Node
        {
            public Issue Issue;
            public Node Left;
            public Node Right;
            public Node(Issue issue) 
            {
                Issue = issue; 
            }
        }

        private Node root;

        public void Insert(Issue issue)
        {
            root = Insert(root, issue);
        }

        private Node Insert(Node node, Issue issue)
        {
            if (node == null)
            {
                return new Node(issue);
            }

            if (issue.RequestID < node.Issue.RequestID)
            {
                node.Left = Insert(node.Left, issue);
            }
            else if (issue.RequestID > node.Issue.RequestID)
            {
                node.Right = Insert(node.Right, issue);
            }
            else
            {
                throw new InvalidOperationException($"Duplicate IssueID {issue.RequestID} not allowed.");
            }

            return node;
        }

        public Issue FindById(int id)
        {
            var node = root;

            while (node != null)
            {
                if (id == node.Issue.RequestID)
                {
                    return node.Issue;
                }

                if (id < node.Issue.RequestID)
                {
                    node = node.Left;
                }
                else
                {
                    node = node.Right;
                }

            }
            
            return null;
        }

        public List<Issue> GetAllIssues()
        {
            var list = new List<Issue>();
            InOrder(root, list);
            return list;
        }

        private void InOrder(Node node, List<Issue> list)
        {
            if (node == null)
            {
                return;
            }
            
            InOrder(node.Left, list);
            
            list.Add(node.Issue);
            
            InOrder(node.Right, list);
        }
    }
}
