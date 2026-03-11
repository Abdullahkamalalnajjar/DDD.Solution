using DDD.Domain.Common.Results;

namespace DDD.Domain.User.Taskitem;

public static class TaskItemsErrors
{
    public static Error TitleRequired => 
        Error.Validation("TaskItem_Title_Required","Title is required");
    public static Error DescriptionRequired => 
        Error.Validation("TaskItem_Description_Required","Description is required");
}
