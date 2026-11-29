namespace SourceGit.Models
{
    /// <summary>
    /// Virtual history row used to represent uncommitted local changes.
    /// It is not a real commit and cannot be used as a revision.
    /// </summary>
    public class WorkingCopyCommit : Commit
    {
        public const string VirtualSHA = "WORKING_COPY";

        public WorkingCopyCommit(string head, string subject)
        {
            SHA = VirtualSHA;
            Subject = subject;

            if (!string.IsNullOrEmpty(head))
                Parents.Add(head);
        }

        public override bool IsWorkingCopy => true;
    }
}
