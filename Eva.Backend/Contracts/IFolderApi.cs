using Eva.Backend.DTOs;
using Eva.Backend.Objects;

namespace Eva.Backend.Contracts;

public interface IFolderApi
{
    EntrySystemTreeDTO GetSystemTree(string path);
    TreeInfoDTO GetSystemTreeInfo(string path);
}