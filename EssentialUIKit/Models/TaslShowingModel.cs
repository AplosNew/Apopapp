using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
    public class TaslShowingModel
    {
    }

    public class Tasks
    {
        public string Id { get; set; }
        public string TaskDescription { get; set; }
        public string CurrentStatus { get; set; }
        public string TaskDetailDescription { get; set; }
        public string AuthorizationType { get; set; }
        public string ResponsiblePersonId { get; set; }
        public string AddedDate { get; set; }
        public string DueDate { get; set; }
        public string CommitmentDate { get; set; }
    }

    public class closeTask
    {
        public string Id { get; set; }
        public string TaskDescription { get; set; }
        public string CurrentStatus { get; set; }
        public string TaskDetailDescription { get; set; }
        public string ClosingDate { get; set; }
        public string ClosedBy { get; set; }
        public string AuthorizationType { get; set; }
        public string ResponsiblePersonId { get; set; }
        public string AddedDate { get; set; }
        public string DueDate { get; set; }
        public string CommitmentDate { get; set; }
    }

    public class SocialMediaAppModel
    {
        public string Title { get; set; }

        public string Image { get; set; }
    }

    public class ChatTask
    {
        public string Id { get; set; }
        public string TaskManagerMasterId { get; set; }
        public string CreatedById { get; set; }
        public string CommentText { get; set; }
        public string EmployeeName { get; set; }
        public string EmpPicPath { get; set; }

    }

    public class AssignTaskDatals
    {
        public string Id { get; set; }
        public string TaskManagerMasterId { get; set; }
        public string AuthorizationType { get; set; }
        public string ResponsiblePersonId { get; set; }
        public string EmployeeName { get; set; }
        public string EmpPicPath { get; set; }

    }

}
