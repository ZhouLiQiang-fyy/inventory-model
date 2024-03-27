<template>
	<div class="app-container">
		<div>
      <el-row :gutter="10" class="mb8">
			  <span>请新增查询条件：</span>
      </el-row>
      <el-row :gutter="10" class="mb8">
        <el-col :span="1.5">
          <el-button type="primary" plain icon="plus" @click="handleAddCondition">{{ $t('btn.add') }}</el-button>
        </el-col>
        <el-col :span="1.5">
          <el-button type="danger" plain icon="delete" :disabled="multiple" @click="handleDeleteCondition">{{ $t('btn.delete') }}</el-button>
        </el-col>
      </el-row>
      <el-table :data="conditionDataList" border @selection-change="handleConditionSelectionChange">
        <el-table-column type="selection" width="50" align="center" />
        <el-table-column label="序号" align="center" prop="index" width="100"></el-table-column>
				<el-table-column label="物料分组" align="center" prop="materialGroup" width="300">
          <template #default="scope">
            <el-select v-model="scope.row.materialGroup" placeholder="物料分组" clearable filterable>
              <el-option v-for="item in materialGroups" :key="item.value" :label="item.label" :value="item.value" />
            </el-select>
          </template>
        </el-table-column>
				<el-table-column label="物料描述或规格型号" align="center" prop="materialModel" width="300">
          <template #default="scope">
            <el-input v-model="scope.row.materialModel" placeholder="请输入物料描述或规格型号" clearable />
          </template>
        </el-table-column>
        <el-table-column label="物料属性" align="center" prop="materialAttribute" width="300">
          <template #default="scope">
            <el-select v-model="scope.row.materialAttribute" placeholder="物料属性" clearable filterable>
              <el-option v-for="item in materialAttributes" :key="item.value" :label="item.label" :value="item.value" />
            </el-select>
          </template>
        </el-table-column>
        <el-table-column label="存货类别" align="center" prop="inventoryCategory" width="300">
          <template #default="scope">
            <el-select v-model="scope.row.inventoryCategory" placeholder="存货类别" clearable filterable>
              <el-option v-for="item in inventoryCategories" :key="item.value" :label="item.label" :value="item.value" />
            </el-select>
          </template>
        </el-table-column>
			</el-table>
		</div>

    <el-row :gutter="10" class="mb8">
      <el-col :span="1.5">
        <el-button type="primary" icon="search" @click="handleQuery">{{ $t('btn.search') }}</el-button>
      </el-col>
      <el-col :span="1.5">
        <el-button icon="refresh" @click="resetQuery">重置清空</el-button>
      </el-col>
      <el-col :span="1.5">
        <el-button type="warning" plain icon="download" @click="handleExportToExcel">导出Excel</el-button>
      </el-col>
    </el-row>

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
import { getDropDownListNotHaveBom, getNotHaveBomInventoryModelList, exportToExcelNotHaveBom } from "@/api/inventory/inventory";

const { proxy } = getCurrentInstance()
const loading = ref(false)
// 查询结果数据
const inventoryDetailList = ref([])
const total = ref(0)

// 物料分组下拉数据源
const materialGroups = ref([])
// 物料属性下拉数据源
const materialAttributes = ref([])
// 存货类别下拉数据源
const inventoryCategories = ref([])

// 查询条件
const conditionDataList = ref([])
// 勾选的查询条件行数据
const selectConditionIndexList = ref([])

// 查询参数
const state = reactive({
  rules: {},
  form: {},
  queryParams: {
    pageNum: 1,
    pageSize: 10,
    notHaveBomDtoStr: null
  }
})
const { rules, form, queryParams } = toRefs(state)

/** 下拉数据源 */
getDropDownListNotHaveBom().then((res) => {
  materialGroups.value = res.data.materialGroups
  materialAttributes.value = res.data.materialAttributes
  inventoryCategories.value = res.data.inventoryCategories
})

/** 新增查询条件 */
function handleAddCondition() {
  let indexMax = Math.max(...conditionDataList.value.map(d => d.index))
  let temp = {
    index: (indexMax < 0 ? 0 : indexMax) + 1,
    materialGroup: '',
    materialModel: '',
    materialAttribute: '',
    inventoryCategory: ''
  }
  conditionDataList.value.push(temp)
}

/** 删除查询条件 */
function handleDeleteCondition() {
  conditionDataList.value = conditionDataList.value.filter(d => selectConditionIndexList.value.indexOf(d.index) == -1)
  conditionDataList.value.map((item, index) => item.index = index + 1)
}

/** 查询条件选中事件 */
function handleConditionSelectionChange(selection) { 
  selectConditionIndexList.value = selection.map(d => d.index)
}

/** 查询库存 */
function getList() {
  loading.value = true

  queryParams.value.notHaveBomDtoStr = JSON.stringify(conditionDataList.value)

  getNotHaveBomInventoryModelList(queryParams.value).then((res) => {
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

/** 重置清空 */
function resetQuery() {
  conditionDataList.value = []
  inventoryDetailList.value = []
  total.value = 0
}

/** 导出库存模型 */
function handleExportToExcel() {
  proxy
    .$confirm('是否确认导出所有库存模型数据项?', '警告', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    })
    .then(function () {
      return exportToExcelNotHaveBom(JSON.stringify(conditionDataList.value))
    })
    .then((response) => {
      proxy.download(response.data.path)
    })
}
</script>