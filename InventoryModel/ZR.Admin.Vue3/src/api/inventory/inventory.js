import request from '@/utils/request'

// 查询库存模型
export function getInventoryModelList(query) {
	return request({
		url: '/inventory/GetInventoryModelHaveBomList',
		method: 'get',
		params: query
	})
}

// 导出有BOM库存模型
export function exportToExcelHaveBom(query) {
	return request({
		url: '/inventory/ExportToExcelHaveBom?orderDtoStr=' + query,
		method: 'get'
	})
}

// 获取无BOM查询下拉数据源
export function getDropDownListNotHaveBom() {
	return request({
		url: '/inventory/GetDropDownListNotHaveBom',
		method: 'get'
	})
}

// 查询无BOM库存模型
export function getNotHaveBomInventoryModelList(query) {
	return request({
		url: '/inventory/GetNotHaveBomInventoryModelList',
		method: 'get',
		params: query
	})
}

// 导出无BOM库存模型
export function exportToExcelNotHaveBom(query) {
	return request({
		url: '/inventory/ExportToExcelNotHaveBom?notHaveBomDtoStr=' + query,
		method: 'get'
	})
}