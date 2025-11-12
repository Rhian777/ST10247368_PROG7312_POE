using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using PROG7312_MunicipalServices.Models;

namespace PROG7312_MunicipalServices.Data
{
    public class RequestManager
    {
        private static RequestManager _instance;
        public static RequestManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new RequestManager();
                }
                return _instance;
            }
        }

        private int nextId = 1000;
        public int GenerateNextId()
        {
            return nextId++;
        }

        private BinarySearchTree _issueTree;

        public BinarySearchTree IssueTree
        {
            get { return _issueTree; }
            private set { _issueTree = value; }
        }

        private MinHeap _issueHeap;

        public MinHeap IssueHeap
        {
            get { return _issueHeap; }
            private set { _issueHeap = value; }
        }

        private Graph _locationGraph;

        public Graph LocationGraph
        {
            get { return _locationGraph; }
            private set { _locationGraph = value; }
        }

        private Regex WardPattern;

        private RequestManager() 
        {
            _issueTree = new BinarySearchTree();
            _issueHeap = new MinHeap();
            _locationGraph = new Graph();
            WardPattern = new Regex(@"^Ward\s*\d+$", RegexOptions.IgnoreCase);
        }

        public void AddIssue(Issue issue)
        {
            if (issue == null || string.IsNullOrWhiteSpace(issue.Location))
            {
                return;
            }

            if (!WardPattern.IsMatch(issue.Location))
            {
                throw new ArgumentException("Invalid location format. Must be 'Ward <number>'.");
            }

            issue.RequestID = GenerateNextId();

            IssueTree.Insert(issue);

            IssueHeap.Insert(issue);

            LocationGraph.AddIssue(issue);
        }

        public Issue FindIssueById(int id)
        {
            return IssueTree.FindById(id);
        }

        public IEnumerable<Issue> GetAllIssues()
        {
            return IssueTree.GetAllIssues();
        }

        public Issue GetTopPriorityIssue()
        {
            return IssueHeap.PeekMin();
        }

        public IEnumerable<string> GetAllWards()
        {
            return LocationGraph.GetAllWards();
        }

        public IEnumerable<Issue> GetIssuesByWard(string ward)
        {
            return LocationGraph.GetIssuesByWard(ward);
        }

        public List<(string, string, int)> GetWardMST()
        {
            return LocationGraph.ComputeMST();
        }

    }
}
