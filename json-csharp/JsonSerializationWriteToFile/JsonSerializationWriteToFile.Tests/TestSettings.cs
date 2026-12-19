using Xunit;

// Both test classes write files with the same names into the same folder.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
