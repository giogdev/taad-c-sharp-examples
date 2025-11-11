#region class init

using net_core_10_examples.c_sharp_14;

Fields cs14Field = new Fields();
ExtensionsMembers cs14Extensions = new ExtensionsMembers();
NullAssignments cs14NullAssignements = new NullAssignments();
SpanConversions cs14SpanConversions = new SpanConversions();
NameOf cs14NameOf = new NameOf();
LambdaParameters cs14LambdaParameters = new LambdaParameters();

#endregion

Console.WriteLine("##############################################");
Console.WriteLine("C# 14 exmples");
Console.WriteLine("##############################################");

cs14Field.RunExample();
cs14Extensions.RunExample();
cs14NullAssignements.RunExample();
cs14SpanConversions.RunExample();
cs14NameOf.RunExample();
cs14LambdaParameters.RunExample();

Console.ReadKey();