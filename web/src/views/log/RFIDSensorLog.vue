<template>
  <div class="page-container">
    <el-form :inline="true" :model="query" class="search-bar">
      <el-form-item label="厂房代码"><el-input v-model="query.plantCode" clearable placeholder="厂房代码" /></el-form-item>
      <el-form-item label="门洞名称"><el-input v-model="query.doorWayName" clearable placeholder="门洞名称" /></el-form-item>
      <el-form-item label="标签编码"><el-input v-model="query.tagCode" clearable placeholder="标签编码" /></el-form-item>
      <el-form-item label="读取时间">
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
      <el-table-column prop="plantCode" label="厂房" />
      <el-table-column prop="doorWayName" label="门洞" />
      <el-table-column prop="sensorCode" label="读卡器编码" />
      <el-table-column prop="sensorIp" label="读卡器IP" />
      <el-table-column prop="sensorMac" label="读卡器MAC" />
      <el-table-column prop="tagCode" label="标签编码" />
      <el-table-column prop="rssi" label="信号强度" width="90" />
      <el-table-column prop="readTime" label="读取时间" width="160" />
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
import { rfidSensorLogApi } from '@/api/modules'
import { useCrud } from '@/composables/useCrud'

const { loading, list, total, pageNo, pageSize, query, search, reset, onPageChange, onSizeChange, load } =
  useCrud(rfidSensorLogApi, { plantCode: '', doorWayName: '', tagCode: '', startTime: null, endTime: null })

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

onMounted(load)
</script>
