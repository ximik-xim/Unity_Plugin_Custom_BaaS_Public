using System;
using Parse;
using UnityEngine;

public class GetNameCollectionAndDocumentPath : AbsGetNameCollectionAndDocument
{
    [SerializeField]
    private TemplatePath _templatePathCollection;
    
    [SerializeField]
    private TemplatePath _templatePathDocument;

    public override string GetNameCollection => _templatePathCollection.GetData();

    public override string GetNameDocument => _templatePathDocument.GetData();
}
