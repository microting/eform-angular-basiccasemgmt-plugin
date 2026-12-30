// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Threading.Tasks;
using CaseManagement.Pn.Abstractions;
using Microting.eForm.Infrastructure.Constants;
using Microting.eFormApi.BasePn.Abstractions;
using Microting.eFormApi.BasePn.Infrastructure.Models.API;

namespace CaseManagement.Pn.Services
{
    public class CaseManagementCasesService : ICaseManagementCasesService
    {
        private readonly IEFormCoreService _coreHelper;
        private readonly ICaseManagementLocalizationService _localizationService;

        public CaseManagementCasesService(IEFormCoreService coreHelper,
            ICaseManagementLocalizationService localizationService)
        {
            _coreHelper = coreHelper;
            _localizationService = localizationService;
        }
        
//        public async Task<OperationDataResult<CaseListModel>> Index(CaseRequestModel requestModel)
//        {
//            try
//            {
//                var core = await _coreHelper.GetCore();
//                var caseList = await core.CaseReadAll(requestModel.TemplateId, null, null,
//                    Constants.WorkflowStates.NotRemoved, requestModel.NameFilter,
//                    requestModel.IsSortDsc, requestModel.Sort, requestModel.PageIndex, requestModel.PageSize);
//                var model = new CaseListModel()
//                {
//                    NumOfElements = caseList.NumOfElements,
//                    PageNum = caseList.PageNum,
//                    Cases = caseList.Cases
//                };
//
//                return new OperationDataResult<CaseListModel>(true, model);
//            }
//            catch (Exception)
//            {
//                return new OperationDataResult<CaseListModel>(false, _localizationService.GetString("CaseLoadingFailed"));
//            }
//        }
    }
}