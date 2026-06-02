<template>
  <div class="page-container">
    <el-form :inline="true" :model="query" class="search-bar">
      <el-form-item label="设备编码"><el-input v-model="query.deviceCode" clearable placeholder="设备编码" /></el-form-item>
      <el-form-item label="读卡器编码"><el-input v-model="query.sensorCode" clearable placeholder="读卡器编码" /></el-form-item>
      <el-form-item label="厂房代码"><el-input v-model="query.plantCode" clearable placeholder="厂房代码" /></el-form-item>
      <el-form-item label="过账类型">
        <el-select v-model="query.postingType" clearable placeholder="全部" style="width: 120px">
          <el-option v-for="o in postingTypeOptions" :key="o.value" :label="o.label" :value="o.value" />
        </el-select>
      </el-form-item>
      <el-form-item label="感应时间">
        <el-date-picker v-model="range" type="datetimerange" value-format="YYYY-MM-DD HH:mm:ss"
          start-placeholder="开始" end-placeholder="结束" />
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click="doSearch">查询</el-button>
        <el-button @click="doReset">重置</el-button>
      </el-form-item>
    </el-form>

    <div class="table-toolbar"><el-button type="primary" @click="openForm()">新增</el-button></div>

    <el-table :data="list" v-loading="loading" border stripe>
      <el-table-column type="index" label="#" width="50" />
      <el-table-column prop="deviceCode" label="设备编码" />
      <el-table-column prop="sensorCode" label="读卡器编码" />
      <el-table-column prop="baseName" label="基地名称" />
      <el-table-column prop="plantCode" label="厂房代码" />
      <el-table-column prop="doorWayName" label="门洞名称" />
      <el-table-column prop="floor" label="楼层" width="70" />
      <el-table-column prop="sensingTime" label="感应时间" width="160" />
      <el-table-column label="过账类型" width="90"><template #default="{ row }">{{ labelOf(postingTypeOptions, row.postingType) }}</template></el-table-column>
      <el-table-column label="操作" width="150" fixed="right">
        <template #default="{ row }">
          <el-button link type="primary" @click="openForm(row)">编辑</el-button>
          <el-button link type="danger" @click="handleDelete(row)">删除</el-button>
        </template>
      </el-table-column>
    </el-table>

    <div class="pagination-bar">
      <el-pagination background layout="total, sizes, prev, pager, next" :total="total"
        :current-page="pageNo" :page-size="pageSize" :page-sizes="[10, 20, 50, 100]"
        @current-change="onPageChange" @size-change="onSizeChange" />
    </div>

    <el-dialog v-model="dialogVisible" :title="form.id ? '编辑上报数据' : '新增上报数据'" width="480px">
      <el-form ref="formRef" :model="form" label-width="100px">
        <el-form-item label="设备编码"><el-input v-model="form.deviceCode" /></el-form-item>
        <el-form-item label="读卡器编码"><el-input v-model="form.sensorCode" /></el-form-item>
        <el-form-item label="基地名称"><el-input v-model="form.baseName" /></el-form-item>
        <el-form-item label="厂房代码"><el-input v-model="form.plantCode" /></el-form-item>
        <el-form-item label="门洞名称"><el-input v-model="form.doorWayName" /></el-form-item>
        <el-form-item label="楼层"><el-input v-model="form.floor" /></el-form-item>
        <el-form-item label="过账类型">
          <el-select v-model="form.postingType" style="width: 100%">
            <el-option v-for="o in postingTypeOptions" :key="o.value" :label="o.label" :value="o.value" />
          </el-select>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" @click="submitForm">保存</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { sensorReportApi } from '@/api/modules'
import { useCrud } from '@/composables/useCrud'
import { postingTypeOptions, labelOf } from '@/utils/enums'

const { loading, list, total, pageNo, pageSize, query, load, search, reset, onPageChange, onSizeChange, handleDelete } =
  useCrud(sensorReportApi, { deviceCode: '', sensorCode: '', plantCode: '', postingType: null, startTime: null, endTime: null })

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

const dialogVisible = ref(false)
const formRef = ref()
const form = ref({})

function openForm(row) {
  form.value = row ? { ...row } : { deviceCode: '', sensorCode: '', baseName: '', plantCode: '', doorWayName: '', floor: '', postingType: 1 }
  dialogVisible.value = true
}

async function submitForm() {
  if (form.value.id) await sensorReportApi.update(form.value)
  else await sensorReportApi.create(form.value)
  ElMessage.success('保存成功')
  dialogVisible.value = false
  load()
}

onMounted(load)
</script>
