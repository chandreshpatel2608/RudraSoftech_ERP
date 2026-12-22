  
ALTER PROCEDURE [dbo].[Proc_EstimatePrint]  
(                        
 @Code int                        
)                    
AS                  
SELECT tranEstimateHeader.DocumentDate,       
  tranEstimateHeader.DocumentNoPrefix+''+tranEstimateHeader.DocumentNo+''+tranEstimateHeader.DocumentNoSufix As DocumentNo,      
  tranEstimateHeader.CustomerName,      
  ISNULL(mstCustomer.Address1,'') As Address1,      
  ISNULL(mstCustomer.GSTNO,'') As Address2,      
  tranEstimateHeader.CityName,      
  tranEstimateHeader.Notes,      
  ISNULL(mstCustomer.MobileNo,'') As CustomerMobileNo,               
  ISNULL(mstCompany.Name,'') As CompanyName,                   
  ISNULL(mstCompany.Address1,'') As CompanyAddress1,                   
  ISNULL(mstCompany.Address2,'') As CompanyAddress2,                      
  ISNULL(mstCity.Name,'') AS CompanyCity,                   
  ISNULL(mstCompany.PinCode,'') As CompanyPinCode,                   
  ISNULL(mstCompany.PhoneNo,'') As CompanyPhoneNo,                   
  ISNULL(mstCompany.MobileNo,'') As CompanyMobileNo,                   
  ISNULL(mstCompany.EmailID,'') As CompanyEmailID,                   
  ISNULL(mstCompany.WebSite,'') As CompanyWebSite,                   
  ISNULL(mstCompany.CSTNo,'') As CompanyCSTNo,                   
  ISNULL(mstCompany.STNo,'') As CompanySTNo,               
  ISNULL(mstCompany.PrintMode,1) As PrintMode,               
  ISNULL(mstCompany.SalesBillFileName,'') As SalesBillFileName,                   
  ISNULL(mstUser.Name,'') As BillEntryUserName,        
  --ISNULL(mstTagItem.Name,ISNULL(mstItem.Name,''))  As ItemName,      
ISNULL(mstItem.Name,'')  As ItemName,    
  tranEstimateDetail.Quantity As Quantity,          
  tranEstimateDetail.Rate As Rate,          
  tranEstimateDetail.NetRate As NetRate,          
  tranEstimateDetail.VATAmount As ItemVATAmount,          
  tranEstimateDetail.AddVATAmount As ItemAddVATAmount,          
  tranEstimateDetail.DiscountPercentage As LessPercentage,           
  tranEstimateDetail.DiscountAmount As LessAmount,          
  tranEstimateDetail.Amount As Amount,      
  tranEstimateHeader.GrossAmount,  
  tranEstimateHeader.DiscountAmount,  
  tranEstimateHeader.RoundOffAmount,  
  tranEstimateHeader.NetAmount  
FROM tranEstimateHeader      
  LEFT JOIN tranEstimateDetail On tranEstimateHeader.code = tranEstimateDetail.HeaderCode      
  LEFT JOIN mstCompany ON tranEstimateHeader.CompanyCode = mstCompany.Code                  
  LEFT JOIN mstUser On tranEstimateHeader.UserCode = mstUser.Code                  
  LEFT JOIN mstCustomer ON tranEstimateHeader.CustomerCode = mstCustomer.Code                  
  LEFT JOIN mstCity ON mstCompany.CityCode = mstCity.Code       
  --RIGHT JOIN mstTagItem ON tranEstimateDetail.TagItemCode = mstTagItem.ItemCode          
  LEFT JOIN mstItem ON tranEstimateDetail.TagItemCode = mstItem.Code         
Where tranEstimateHeader.Code = @Code  