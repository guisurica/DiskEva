using Eva.Backend.DTOs;

namespace Eva.Core.App.Interfaces;

public interface ITreeRender<TRender>
{
    TRender Render(EntrySystemTreeDTO entrySystemTree);
}