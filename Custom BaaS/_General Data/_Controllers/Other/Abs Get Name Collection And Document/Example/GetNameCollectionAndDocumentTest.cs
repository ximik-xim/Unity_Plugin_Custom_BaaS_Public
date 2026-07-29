using UnityEngine;

public class GetNameCollectionAndDocumentTest : AbsGetNameCollectionAndDocument
{
    [SerializeField]
    private string _nameCollection = "testCol";
    [SerializeField]
    private string _nameDocument = "5F6Bo8wmDX";

    public override string GetNameCollection => _nameCollection;
    public override string GetNameDocument => _nameDocument;
}
