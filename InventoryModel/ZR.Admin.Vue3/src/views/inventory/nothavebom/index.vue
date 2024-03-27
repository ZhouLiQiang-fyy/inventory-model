<template>
	<div class="app-container">
		<div>
      <el-form :model="queryParams" ref="queryForm" :inline="true" v-show="showSearch">
      <el-form-item label="物料分组" prop="materialGroup">
        <el-select v-model="queryParams.materialGroup" placeholder="物料分组" clearable filterable>
          <el-option v-for="item in materialGroups" :key="item.value" :label="item.label" :value="item.value" />
        </el-select>
      </el-form-item>
      <el-form-item label="物料描述或规格型号" prop="materialModel">
        <el-input v-model="queryParams.materialModel" placeholder="请输入物料描述或规格型号" clearable />
      </el-form-item>
      <el-form-item label="物料属性" prop="materialAttribute">
        <el-select v-model="queryParams.materialAttribute" placeholder="物料属性" clearable filterable>
          <el-option v-for="item in materialAttributes" :key="item.value" :label="item.label" :value="item.value" />
        </el-select>
      </el-form-item>
      <el-form-item label="存货类别" prop="inventoryCategory">
        <el-select v-model="queryParams.inventoryCategory" placeholder="存货类别" clearable filterable>
          <el-option v-for="item in inventoryCategories" :key="item.value" :label="item.label" :value="item.value" />
        </el-select>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" icon="search" @click="handleQuery">{{ $t('btn.search') }}</el-button>
        <el-button icon="refresh" @click="resetQuery">{{ $t('btn.reset') }}</el-button>
      </el-form-item>
    </el-form>
		</div>

    <el-table :data="inventoryDetailList" border>
      <el-table-column label="组织" align="center" prop="organization" width="180"></el-table-column>
      <el-table-column label="仓库" align="center" prop="warehouse"></el-table-column>
      <el-table-column label="物料组别" align="center" prop="materialGroup"></el-table-column>
      <el-table-column label="物料编码" align="center" prop="material"></el-table-column>
      <el-table-column label="物料描述" align="center" prop="materialName"></el-table-column>
      <el-table-column label="规格型号" align="center" prop="specificationAndModel"></el-table-column>
      <el-table-column label="是否呆滞" align="center" prop="isDull"></el-table-column>
      <el-table-column label="物料属性" align="center" prop="materialAttribute"></el-table-column>
      <el-table-column label="存货类别" align="center" prop="inventoryCategory"></el-table-column>
      <el-table-column label="库存数量" align="center" prop="inventoryQty"></el-table-column>
      <el-table-column label="单位" align="center" prop="unit"></el-table-column>
      <!-- <el-table-column label="入库日期" align="center" prop="entryTime"></el-table-column> -->
    </el-table>
    <pagination v-show="total > 0" :total="total" v-model:page="queryParams.pageNum" v-model:limit="queryParams.pageSize" @pagination="getList" />
	</div>
</template>

<script setup name="inventory">
import { getDropDownListNotHaveBom, getNotHaveBomInventoryModelList } from "@/api/inventory/inventory";

const { proxy } = getCurrentInstance()
const loading = ref(false)
// 显示搜索条件
const showSearch = ref(true)
const inventoryDetailList = ref([])
const total = ref(0)

//物料分组下拉数据源
const materialGroups = ref([])
//物料属性下拉数据源
const materialAttributes = ref([])
//存货类别下拉数据源
const inventoryCategories = ref([])

// 查询参数
const state = reactive({
  rules: {},
  form: {},
  queryParams: {
    pageNum: 1,
    pageSize: 10,
    materialGroup: null,
    materialModel: undefined,
    materialAttribute: undefined,
    inventoryCategory: null
  }
})
const { rules, form, queryParams } = toRefs(state)

getDropDownListNotHaveBom().then((res) => {
  materialGroups.value = res.data.materialGroups
  materialAttributes.value = res.data.materialAttributes
  inventoryCategories.value = res.data.inventoryCategories
})

/** 查询库存 */
function getList() {
  loading.value = true
  getNotHaveBomInventoryModelList(queryParams.value).then((res) => {
    console.log(res.data)
    inventoryDetailList.value = res.data.result
    total.value = res.data.totalNum
    loading.value = false
  })
}

/** 搜索按钮操作 */
function handleQuery() {
  queryParams.value.pageNum = 1
  getList()
}
/** 重置按钮操作 */
function resetQuery() {
  proxy.resetForm('queryForm')
  //handleQuery()
}

</script>