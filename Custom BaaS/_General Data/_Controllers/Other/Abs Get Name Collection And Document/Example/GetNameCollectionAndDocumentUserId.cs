using UnityEngine;

public class GetNameCollectionAndDocumentUserId : AbsGetNameCollectionAndDocument
{
    [SerializeField]
    private TemplatePath _templatePathCollection;
    
    [SerializeField]
    private GetDKOPatch _patchUserData;
    private AbsUserServerData _userServerData;
    
    public override string GetNameCollection => _templatePathCollection.GetData();
    public override string GetNameDocument => _userServerData.GetUserId();
    
    
    private void Awake()
    {
        if (_patchUserData.Init == false)
        {
            _patchUserData.OnInit += OnInitPatchLoginUser;
        }
        
        CheckInit();
    }
    
    private void OnInitPatchLoginUser()
    {
        if (_patchUserData.Init == true)
        {
            _patchUserData.OnInit -= OnInitPatchLoginUser;
            CheckInit();
        }
    }
    
    private void CheckInit()
    {
        if (_patchUserData.Init == true)  
        {
            _userServerData = _patchUserData.GetDKO<DKODataInfoT<AbsUserServerData>>().Data;
        }
    }
    

}
