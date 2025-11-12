**Municipal Services Application**

Project type: C# Windows Forms (.NET Framework)
Target Framework: .NET Framework 4.7.2 (or 4.7+)

**Files to include in Visual Studio project:**
•	Program.cs
•	MainForm.cs
•	ReportIssuesForm.cs
•	ServiceRequestStatusForm.cs
•	Models.cs
•	RequestManager.cs
•	BST.cs
•	MinHeap.cs
•	Graph.cs

**How to compile & run:**
1.	Open Visual Studio 2022.
2.	Open the project named "PROG7312_MunicipalServices"
3.	Ensure the Program.cs is the default start-up file and is present in the project.
4.	Click Build and select Clean Solution
5.	Click Build Solution and run the .exe 

**How to Use:**
•	The menu screen will appear  with 3 options to choose from, “Report Issues”, “Local Events” and “Service Request Status”
•	Click the option you would like to explore
•	Once directed to the appropriate screen, follow the on-screen prompts to complete the forms or actions required per screen


**Key Features of the Application:**
1.	Report an Issue
The application encapsulates an interface for users to handle issues and service requests of a local municipality. Thus a feature was created to allow users to report local municipal issues, thus requesting service to solve the issue. The user is prompted to fill in details of the issue and is given constant feedback on the progress of the completion of the form. This serves as a user-friendly method to encourage users to complete task s and to keep them updated and informed of the current situation of their task at hand. On submission of the issue, the details of the issue are displayed back to the user for confirmation and assigned a unique RequestID which will be used later in a BST, MinHeap and Graph. 

2.	Local Event Management
Another feature on this application is the maintenance and submission of local events in the community. This interface allows users to track local events currently happening and allows user to add on any new events upcoming. The feature displays all events in chronological order making it easy to view and understand, additionally there are several search and filter options to give the user the ability to search for specific information instead of reading through endless entries. The main goal was an easy-to-use central storage of local events for all users to access at any given time.

3.	Service Status Report
An application that allows you to report an issue but gives no feedback or tracking ability is ultimately useless, thus a feature to view the status of issues is offered on this application. The BST stores issues by their RequestID, making it easy to traverse and search through for users to check updates on a specific request. Additionally, the MinHeap sorts the requests by priority (which is previously determined) to give a sense of urgency when viewing all issues/reports. Lastly the Wards (locations) of all issues are connected by a weighted graph and displayed to incorporate geographical approach to where the issues originate from. 

Improvements based on Lecturer Feedback

My lecturer had mentioned 3 main areas of concern in my project, namely, poor GUI design, usage of AI and lack of advanced data structure. To overcome these issues, a running theme was added in Part 2 with a colour scheme and municipality logo to give the impression of a “whole” application theme and a more user-friendly GUI. Additionally, AI was not used for the main development of Part 3, instead only consulted for touch ups and mentioned in the “AI Declaration” later on. Lastly, advanced data structures, such as, BST, MinHeap, Priority Queues and Stacks were implemented in Part 2 and 3. 

**Notes:**
•	This solution highlights the aspects of Task 3: maintaining balance similar to BST/AVL trees, utilizing a Min-Heap priority queue, and conducting graph traversals along with calculations for Minimum Spanning Trees (MST).
•	All data is kept in memory for the purposes of this task. Although persistence via file or database storage isn't presently available, it is a capability that can be added

**YouTube Link:**

https://youtu.be/nEr9a_dM9ik 

**GitHub Link:**

https://github.com/Rhian777/ST10247368_PROG7312_POE.git 
