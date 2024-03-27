<template>
	<div class="app-container">
		<div>
      <el-row :gutter="10" class="mb8">
			  <span>请输入订单产品编号和数量：</span>
      </el-row>
      <el-row :gutter="10" class="mb8">
        <el-col :span="1.5">
          <el-button type="primary" plain icon="plus" @click="handleAddOrder">{{ $t('btn.add') }}</el-button>
        </el-col>
        <el-col :span="1.5">
          <el-button type="danger" plain icon="delete" :disabled="multiple" @click="handleDeleteOrder">{{ $t('btn.delete') }}</el-button>
        </el-col>
      </el-row>
			<el-table :data="orderDataList" border @selection-change="handleOrderSelectionChange">
        <el-table-column type="selection" width="50" align="center" />
        <el-table-column label="序号" align="center" prop="index" width="100"></el-table-column>
				<el-table-column label="订单产品编号" align="center" prop="orderProductNumber" width="500">
          <template #default="scope">
            <el-input v-model="scope.row.orderProductNumber"></el-input>
          </template>
        </el-table-column>
				<el-table-column label="数量" align="center" prop="orderQuantity" width="300">
          <template #default="scope">
            <el-input-number v-model="scope.row.orderQuantity" :min="0"></el-input-number>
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

    <el-table :data="inventoryDetailList" row-key="material" border>
      <el-table-column label="层级" align="center" prop="treeIndex"></el-table-column>
      <el-table-column label="物料编码" align="center" prop="material"></el-table-column>
      <el-table-column label="物料描述" align="center" prop="materialName"></el-table-column>
      <el-table-column label="是否呆滞" align="center" prop="isDull"></el-table-column>
      <el-table-column label="需求总量" align="center" prop="totalDemand"></el-table-column>
      <el-table-column label="库存数量" align="center" prop="inventoryQty"></el-table-column>
      <el-table-column label="单件用量" align="center" prop="menge"></el-table-column>
      <el-table-column label="单价" align="center" prop="unitPrice"></el-table-column>
      <el-table-column label="单位" align="center" prop="unit"></el-table-column>
      <el-table-column label="仓库" align="center" prop="warehouse"></el-table-column>
      <el-table-column label="组织" align="center" prop="organization" width="180"></el-table-column>
      <el-table-column label="入库日期" align="center" prop="entryTime"></el-table-column>
      <el-table-column label="额外采购数量" align="center" prop="additionalPurchaseQuantity"></el-table-column>
      <el-table-column label="额外采购费用" align="center" prop="additionalPurchaseCost"></el-table-column>
    </el-table>
    <pagination v-show="total > 0" :total="total" v-model:page="queryParams.pageNum" v-model:limit="queryParams.pageSize" @pagination="getList" />
	</div>
</template>

<script setup name="inventory">
import { getInventoryModelList,exportToExcelHaveBom } from "@/api/inventory/inventory";

const { proxy } = getCurrentInstance()

// 订单产品编号和数量表格数据
const orderDataList = ref([])
// 勾选的订单行数据
const selectOrderIndexList = ref([])

// 物料库存数据
const inventoryDetailList = ref([])

const loading = ref(false)
// 数据总量
const total = ref(0)

const state = reactive({
  rules: {},
  form: {},
  queryParams: {
    pageNum: 1,
    pageSize: 50,
    orderDtoStr: null
  }
})
const { rules, form, queryParams } = toRefs(state)

/** 新增订单行 */
function handleAddOrder() {
  let indexMax = Math.max(...orderDataList.value.map(d => d.index))
  let temp = {
    index: (indexMax < 0 ? 0 : indexMax) + 1,
    orderProductNumber: '',
    orderQuantity: ''
  }
  orderDataList.value.push(temp)
}

/** 删除订单行 */
function handleDeleteOrder() {
  orderDataList.value = orderDataList.value.filter(d => selectOrderIndexList.value.indexOf(d.index) == -1)
  orderDataList.value.map((item, index) => item.index = index + 1)
}

/** 订单表格选中事件 */
function handleOrderSelectionChange(selection) { 
  selectOrderIndexList.value = selection.map(d => d.index)
}

/** 查询按钮 */
function handleQuery() {
  queryParams.value.pageNum = 1
  getList()
}

/** 查询库存模型 */
function getList() {
  loading.value = true

  queryParams.value.orderDtoStr = JSON.stringify(orderDataList.value)

  getInventoryModelList(queryParams.value).then((response) => {
    inventoryDetailList.value = response.data.result
    total.value = response.data.totalNum
    loading.value = false
  })
}

/** 重置清空 */
function resetQuery() {
  orderDataList.value = []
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
      return exportToExcelHaveBom(JSON.stringify(orderDataList.value))
    })
    .then((response) => {
      proxy.download(response.data.path)
    })
}
</script>