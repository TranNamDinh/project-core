using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class point_TempInvoiceTransaction
{
    public int Id { get; set; }

    public DateTime CreationTime { get; set; }

    public long? CreatorUserId { get; set; }

    public DateTime? LastModificationTime { get; set; }

    public long? LastModifierUserId { get; set; }

    public bool IsDeleted { get; set; }

    public long? DeleterUserId { get; set; }

    public DateTime? DeletionTime { get; set; }

    public int TenantId { get; set; }

    public string? DIST_CD { get; set; }

    public string? CUST_CD { get; set; }

    public string? SLSMAN_CD { get; set; }

    public string? INV_NO { get; set; }

    public string? INV_KEY { get; set; }

    public string? SO_NO { get; set; }

    public string? SO_KEY { get; set; }

    public string? TINV_NO { get; set; }

    public string? WHS_CD { get; set; }

    public string? INV_TYPE { get; set; }

    public string? INV_IND { get; set; }

    public string? BILLTO_CD { get; set; }

    public string? SHIPTO_CD { get; set; }

    public string? DIST_TAX_ID { get; set; }

    public string? CUST_TAXREGNO { get; set; }

    public string? CUST_MUNICIPALNO { get; set; }

    public string? SUBDIST_IND { get; set; }

    public string? CUST_TYPE { get; set; }

    public string? PO_NO { get; set; }

    public DateTime? SO_DT { get; set; }

    public DateTime? INV_DT { get; set; }

    public DateTime? CREATE_DT { get; set; }

    public DateTime? DELIVERY_DT { get; set; }

    public string? BU_CD { get; set; }

    public string? INVTERM_CD { get; set; }

    public string? INV_STATUS { get; set; }

    public string? REF_NO { get; set; }

    public string? TAX_INV_NO { get; set; }

    public decimal? GROSS_TTL { get; set; }

    public decimal? NET_TTL { get; set; }

    public decimal? NET_TTL_TAX { get; set; }

    public decimal? ADJ_AMT { get; set; }

    public decimal? TAXABLE_AMT { get; set; }

    public decimal? TAXABLE_AMT_FOC { get; set; }

    public decimal? NONTAXABLE_AMT { get; set; }

    public decimal? TAX_PERC1 { get; set; }

    public decimal? TAX_PERC2 { get; set; }

    public decimal? TAX_PERC3 { get; set; }

    public decimal? TAX_TTL1 { get; set; }

    public decimal? TAX_TTL2 { get; set; }

    public decimal? TAX_TTL3 { get; set; }

    public decimal? TAX_TTL { get; set; }

    public decimal? PRC_TAX_TTL1 { get; set; }

    public decimal? PRC_TAX_TTL2 { get; set; }

    public decimal? PRC_TAX_TTL3 { get; set; }

    public decimal? PRC_TAX_TTL { get; set; }

    public decimal? CUST_DISC_PERC { get; set; }

    public decimal? CUST_DISC_AMT { get; set; }

    public decimal? PRD_DISC_TTL { get; set; }

    public decimal? CLAIM_DISC { get; set; }

    public decimal? DIST_DISC { get; set; }

    public decimal? PROMO_DISC { get; set; }

    public decimal? SLS_DISC { get; set; }

    public decimal? CASH_DISC { get; set; }

    public decimal? CUST_GRP_DISC { get; set; }

    public decimal? ADD_TAX_AMT { get; set; }

    public string? REMARK { get; set; }

    public string? UPLDW_STATUS { get; set; }

    public DateTime? SVR_UPLDW_DT { get; set; }

    public string? CREATED_BY { get; set; }

    public string? SVR_CLIENT { get; set; }

    public DateTime? HHT_SUBMIT_DT { get; set; }

    public string? VISIT_KEY { get; set; }

    public decimal? PRN_NO { get; set; }

    public decimal? PRN_NO_TAX { get; set; }

    public bool PICKLIST_IND { get; set; }

    public bool NPCLAIM_IND { get; set; }

    public bool SPCLAIM_IND { get; set; }

    public string? DE_IND { get; set; }

    public DateTime? DE_DT { get; set; }

    public string? EXT_IND { get; set; }

    public string? FULL_REVERSAL_IND { get; set; }

    public decimal? VERSION { get; set; }

    public DateTime? SYNCVERSION { get; set; }

    public string? IND { get; set; }

    public decimal? PRN_DO_NO { get; set; }

    public bool ERP_IND { get; set; }

    public string? AGENT_CD { get; set; }

    public DateTime? DW_DT { get; set; }

    public decimal? INV_DISC_TTL { get; set; }

    public string? PRD_CD { get; set; }

    public string? PRD_SLSTYPE { get; set; }

    public int? PRD_INDEX { get; set; }

    public string? UOM_CD1 { get; set; }

    public string? UOM_CD2 { get; set; }

    public string? UOM_CD3 { get; set; }

    public bool TAX_IND { get; set; }

    public string? PRC_TAX_IND { get; set; }

    public string? DEF_UOM_CD { get; set; }

    public decimal? PRD_QTY1 { get; set; }

    public decimal? PRD_QTY2 { get; set; }

    public decimal? PRD_QTY3 { get; set; }

    public decimal? MRP { get; set; }

    public decimal? CP { get; set; }

    public decimal? PRD_LISTPRC { get; set; }

    public decimal? UOM_LISTPRC1 { get; set; }

    public decimal? UOM_LISTPRC2 { get; set; }

    public decimal? UOM_LISTPRC3 { get; set; }

    public decimal? PRC_TAX_PERC1 { get; set; }

    public decimal? PRC_TAX_PERC2 { get; set; }

    public decimal? PRC_TAX_PERC3 { get; set; }

    public decimal? PRC_TAX_AMT1 { get; set; }

    public decimal? PRC_TAX_AMT2 { get; set; }

    public decimal? PRC_TAX_AMT3 { get; set; }

    public decimal? PRC_TAX_AMT { get; set; }

    public decimal? PRD_DISC { get; set; }

    public decimal? GROSS_AMT { get; set; }

    public decimal? PROMO_DISC_DTL { get; set; }

    public decimal? DIST_PROMO_DISC { get; set; }

    public decimal? HQ_PROMO_DISC { get; set; }

    public decimal? SLS_DISC_DTL { get; set; }

    public decimal? CUST_GRP_DISC_DTL { get; set; }

    public decimal? CASH_DISC_PERC { get; set; }

    public decimal? CASH_DISC_DTL { get; set; }

    public decimal? UNIT_TAX { get; set; }

    public decimal? NET_AMT { get; set; }

    public decimal? NET_AMT_TAX { get; set; }

    public decimal? NET_AMT_FOC { get; set; }

    public decimal? CUST_DISC_DTL { get; set; }

    public decimal? TAX_PERC1_DTL { get; set; }

    public decimal? TAX_PERC2_DTL { get; set; }

    public decimal? TAX_PERC3_DTL { get; set; }

    public decimal? TAX_AMT1 { get; set; }

    public decimal? TAX_AMT2 { get; set; }

    public decimal? TAX_AMT3 { get; set; }

    public decimal? TAX_AMT { get; set; }

    public decimal? ADD_TAX_PERC { get; set; }

    public decimal? ADD_TAX_AMT_DTL { get; set; }

    public decimal? PURCHASE_RATE { get; set; }

    public decimal? DIST_DISC_DTL { get; set; }

    public decimal? UOM_CONV_FACTOR_SML1 { get; set; }

    public decimal? UOM_CONV_FACTOR_SML2 { get; set; }

    public decimal? UOM_CONV_FACTOR_SML3 { get; set; }

    public string? IND_DTL { get; set; }

    public string? PARENT_PRD { get; set; }

    public string? PARENT_UOM { get; set; }

    public string? MY_TAX_CD { get; set; }

    public decimal? PRICE_ERROR { get; set; }

    public string? MSL_IND { get; set; }

    public decimal? INV_DISC { get; set; }
}
