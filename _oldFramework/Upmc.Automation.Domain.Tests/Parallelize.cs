using Microsoft.VisualStudio.TestTools.UnitTesting;
// The Following is to set up parallel tests at the class level
[assembly: Parallelize(Workers = 4, Scope = ExecutionScope.ClassLevel)]