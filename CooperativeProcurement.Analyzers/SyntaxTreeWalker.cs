using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CooperativeProcurement.Analyzers;

public class SyntaxTreeWalker : CSharpSyntaxWalker
{
    public int NodeCount { get; private set; } = 0;
    public int TokenCount { get; private set; } = 0;

    public override void Visit(SyntaxNode? node)
    {
        if (node != null)
        {
            NodeCount++;
            base.Visit(node);
        }
    }

    public override void VisitToken(SyntaxToken token)
    {
        TokenCount++;
        base.VisitToken(token);
    }

    // Явный обход токенов
    public void VisitAllTokens(SyntaxNode root)
    {
        foreach (var token in root.DescendantTokens())
        {
            TokenCount++;
        }
    }
}
