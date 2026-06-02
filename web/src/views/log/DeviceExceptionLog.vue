<template>
  <div class="page-container">
    <el-form :inline="true" :model="query" class="search-bar">
      <el-form-item label="设备类型">
        <el-select v-model="query.deviceType" clearable placeholder="全部" style="width: 130px">
          <el-option v-for="o in deviceTypeOptions" :key="o.value" :label="o.label" :value="o.value" />
        </el-select>
      </el-form-item>
      <el-form-item label="工厂代码"><el-input v-model="query.factoryCode" clearable placeholder="工厂代码" /></el-form-item>
      <el-form-item label="故障状态">
        <el-select v-model="query.faultState" clearable placeholder="全部" style="width: 120px">
          <el-option v-for="o in faultStateOptions" :key="o.value" :label="o.label" :value="o.value" />
        </el-select>
      </el-form-item>
      <el-form-item label="故障时间">
        <el-date-picker v-model="range" type="datetimerange" value-format="YYYY-MM-DD HH:mm:ss"
          start-placeholder="开始" end-placeholder="结束" />
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click="doSearch">查询</el-button>
        <el-button @click="doReset">重置</el-button>
      </el-form-item>
    </el-form>

    <el-table :data="list" v-loading="loading" border stripe>
      <el-table-column type="index" label="#" width="50" />
      <el-table-column prop="alarmNo" label="告警编号" width="150" />
      <el-table-column label="设备类型" width="90"><template #default="{ row }">{{ labelOf(deviceTypeOptions, row.deviceType) }}</template></el-table-column>
      <el-table-column prop="deviceIp" label="设备IP" />
      <el-table-column prop="macAddress" label="MAC地址" />
      <el-table-column prop="factoryCode" label="工厂" />
      <el-table-column prop="doorWayName" label="门洞" />
      <el-table-column prop="floor" label="楼层" width="70" />
      <el-table-column label="故障状态" width="90">
        <template #default="{ row }"><el-tag :type="row.faultState === 1 ? 'success' : 'danger'">{{ labelOf(faultStateOptions, row.faultState) }}</el-tag></template>
      </el-table-column>
      <el-table-column prop="faultTime" label="故障时间" width="160" />
      <el-table-column prop="recoveryTime" label="恢复时间" width="160" />
      <el-table-column label="故障时长" width="110">
        <template #default="{ row }">{{ formatDuration(row.faultDuration) }}</template>
      </el-table-column>
    </el-table>

    <div class="pagination-bar">
      <el-pagination background layout="total, sizes, prev, pager, next" :total="total"
        :current-page="pageNo" :page-size="pageSize" :page-sizes="[10, 20, 50, 100]"
        @current-change="onPageChange" @size-change="onSizeChange" />
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { deviceExceptionLogApi } from '@/api/modules'
import { useCrud } from '@/composables/useCrud'
import { deviceTypeOptions, faultStateOptions, labelOf } from '@/utils/enums'

const { loading, list, total, pageNo, pageSize, query, search, reset, onPageChange, onSizeChange, load } =
  useCrud(deviceExceptionLogApi, { deviceType: null, factoryCode: '', faultState: null, startTime: null, endTime: null })

const range = ref([])
function doSearch() {
  query.startTime = range.value?.[0] || null
  query.endTime = range.value?.[1] || null
  search()
}
function doReset() {
  range.value = []
  reset()
}

function formatDuration(sec) {
  if (sec == null) return '-'
  const h = Math.floor(sec / 3600)
  const m = Math.floor((sec % 3600) / 60)
  const s = sec % 60
  return `${h}时${m}分${s}秒`
}

onMounted(load)
</script>
