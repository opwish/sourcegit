using System.Threading.Tasks;

namespace SourceGit.Commands
{
    public class QueryCommitFilePatch : Command
    {
        public QueryCommitFilePatch(string repo, string commit, string path)
        {
            WorkingDirectory = repo;
            Context = repo;
            Args = $"show --format= --no-ext-diff --no-color {commit.Quoted()} -- {path.Quoted()}";
        }

        public async Task<Result> ReadAsync()
        {
            return await ReadToEndAsync().ConfigureAwait(false);
        }
    }
}
