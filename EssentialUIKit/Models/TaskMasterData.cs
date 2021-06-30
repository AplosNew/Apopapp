using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
    public class TaskMasterData
    {
        public string Id { get; set; }
        public string AssignedId { get; set; }
        public string isRead { get; set; }
        public string isReadComment { get; set; }
        public string AuditId { get; set; }
        public string AssignedName { get; set; }
        public string DueDate { get; set; }
        public string CreatedBy { get; set; }
        public string ClosedBy { get; set; }
        public string TaskDescription { get; set; }
        public string RevisedCommitmentDate { get; set; }
        public string CommitmentDate { get; set; }
        public string TaskType { get; set; }
        public string CurrentStatus { get; set; }
        public string TaskPriority { get; set; }
        public string TaskCategory { get; set; }
        public string TaskCategoryId { get; set; }
        public string TaskDetailDescription { get; set; }
        public string TaskSubCategory { get; set; }
        public string TaskSubCategoryId { get; set; }
        public string TaskSchedulerMasterId { get; set; }
        public string IssueTransactionId { get; set; }
        public string LastExecutionDate { get; set; }
        public string NextExecutionDate { get; set; }
        public decimal NoOfOccurences { get; set; }
        public string IsExpiredSchedule { get; set; }
        public string ParentTaskManagerMasterId { get; set; }
        public string TaskTypeGroup { get; set; }
        public string ClosingDate { get; set; }
        public string TNATasksId { get; set; }
        public string TakenForNotification { get; set; }
        public string StoryPoint { get; set; }
        public string isOwnTask { get; set; }
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string UpdatedFromIP { get; set; }
        public string AddedFromIP { get; set; }
               
    }
    public class TaskModelData
    {
        public string Ip { get; set; }
        public string EmpId { get; set; }
        public string authorizationtype { get; set; }
        public bool closed { get; set; }

    }
    public class TaskCommentsData
    {
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string UpdatedFromIP { get; set; }
        public string AddedFromIP { get; set; }
        public string Id { get; set; }
        public string TaskManagerMasterId { get; set; }
        public string CreatedById { get; set; }
        public string CreatedTime { get; set; }
        public string CommentText { get; set; }
        public string TaskAthorizationType { get; set; }

    }
    public class TaskAuditData
    {
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string UpdatedFromIP { get; set; }
        public string AddedFromIP { get; set; }
        public string Id { get; set; }
        public string TaskManagerMasterId { get; set; }
        public string AuthorizationType { get; set; }
        public string CommitmentDate { get; set; }
        public string RevisedCommitmentDate { get; set; }
        public string DueDate { get; set; }
        public string ResponsiblePersonId { get; set; }
        public string Remarks { get; set; }
        public string isDone { get; set; }
        public string isRead { get; set; }
        public string isReadComment { get; set; }
        public string TakenForNotification { get; set; }

    }
    public class TaskSubTasksData
    {
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string UpdatedFromIP { get; set; }
        public string AddedFromIP { get; set; }
        public string Id { get; set; }
        public string TaskManagerMasterId { get; set; }
        public string ResponsiblePersonId { get; set; }
        public string TaskDetail { get; set; }
        public string IsDone { get; set; }
        public string Remarks { get; set; }

    }
}
