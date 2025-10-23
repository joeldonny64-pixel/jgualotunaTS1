using CommunityToolkit.Mvvm.Input;
using jgualotunaTS1.Models;

namespace jgualotunaTS1.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}