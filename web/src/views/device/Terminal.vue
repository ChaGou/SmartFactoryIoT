<template>
  <div class="page-container">
    <el-form :inline="true" :model="query" class="search-bar">
      <el-form-item label="厂房">
        <el-select v-model="query.plantCode" clearable filterable placeholder="全部厂房" style="width: 180px">
          <el-option v-for="p in plantList" :key="p.code" :label="p.name" :value="p.code" />
        </el-select>
      </el-form-item>
      <el-form-item label="设备状态">
        <el-select v-model="query.status" clearable placeholder="全部" style="width: 120px">
          <el-option v-for="o in deviceStatusOptions" :key="o.value" :label="o.label" :value="o.value" />
        </el-select>
      </el-form-item>
      <el-form-item label="是否启用">
        <el-select v-model="query.isEnable" clearable placeholder="全部" style="width: 120px">
          <el-option v-for="o in enableOptions" :key="String(o.value)" :label="o.label" :value="o.value" />
        </el-select>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click="search">查询</el-button>
        <el-button @click="reset">重置</el-button>
      </el-form-item>
    </el-form>

    <div class="table-toolbar"><el-button type="primary" @click="openForm()">新增</el-button></div>

    <el-table :data="list" v-loading="loading" border stripe>
      <el-table-column type="index" label="#" width="50" />
      <el-table-column prop="deviceCode" label="设备编码" />
      <el-table-column prop="deviceBrand" label="设备品牌" />
      <el-table-column prop="macAddress" label="MAC地址" />
      <el-table-column prop="deviceIp" label="设备IP" />
      <el-table-column label="设备状态" width="90">
        <template #default="{ row }"><el-tag :type="statusTag(row.status)">{{ labelOf(deviceStatusOptions, row.status) }}</el-tag></template>
      </el-table-column>
      <el-table-column prop="baseCode" label="基地代码" />
      <el-table-column prop="plantCode" label="厂房代码" />
      <el-table-column prop="doorWayName" label="门洞名称" />
      <el-table-column prop="floor" label="楼层" width="70" />
      <el-table-column prop="location" label="位置" />
      <el-table-column prop="factoryCode" label="工厂代码" />
      <el-table-column label="操作" width="220" fixed="right">
        <template #default="{ row }">
          <el-button link type="primary" @click="openForm(row)">编辑</el-button>
          <el-button link :type="row.isEnable ? 'warning' : 'success'" @click="handleEnable(row, !row.isEnable)">{{ row.isEnable ? '禁用' : '启用' }}</el-button>
          <el-button link type="danger" @click="handleDelete(row)">删除</el-button>
        </template>
      </el-table-column>
    </el-table>

    <div class="pagination-bar">
      <el-pagination background layout="total, sizes, prev, pager, next" :total="total"
        :current-page="pageNo" :page-size="pageSize" :page-sizes="[10, 20, 50, 100]"
        @current-change="onPageChange" @size-change="onSizeChange" />
    </div>

    <el-dialog v-model="dialogVisible" :title="form.id ? '编辑自动终端' : '新增自动终端'" width="520px">
      <el-form ref="formRef" :model="form" :rules="rules" label-width="90px">
        <el-form-item label="设备编码" prop="deviceCode"><el-input v-model="form.deviceCode" /></el-form-item>
        <el-form-item label="设备品牌"><el-input v-model="form.deviceBrand" /></el-form-item>
        <el-form-item label="MAC地址"><el-input v-model="form.macAddress" /></el-form-item>
        <el-form-item label="设备IP"><el-input v-model="form.deviceIp" /></el-form-item>
        <el-form-item label="基地代码"><el-input v-model="form.baseCode" /></el-form-item>
        <el-form-item label="厂房代码"><el-input v-model="form.plantCode" /></el-form-item>
        <el-form-item label="门洞名称"><el-input v-model="form.doorWayName" /></el-form-item>
        <el-form-item label="楼层"><el-input v-model="form.floor" /></el-form-item>
        <el-form-item label="位置"><el-input v-model="form.location" /></el-form-item>
        <el-form-item label="工厂代码"><el-input v-model="form.factoryCode" /></el-form-item>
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
import { terminalApi, plantApi } from '@/api/modules'
import { useCrud } from '@/composables/useCrud'
import { deviceStatusOptions, enableOptions, labelOf } from '@/utils/enums'

const { loading, list, total, pageNo, pageSize, query, load, search, reset, onPageChange, onSizeChange, handleDelete, handleEnable } =
  useCrud(terminalApi, { plantCode: '', status: null, isEnable: null })

const plantList = ref([])
const dialogVisible = ref(false)
const formRef = ref()
const form = ref({})
const rules = { deviceCode: [{ required: true, message: '请输入设备编码', trigger: 'blur' }] }

function statusTag(s) { return s === 1 ? 'success' : s === 2 ? 'danger' : 'info' }

function openForm(row) {
  form.value = row ? { ...row } : { deviceCode: '', deviceBrand: '', macAddress: '', deviceIp: '', baseCode: '', plantCode: '', doorWayName: '', floor: '', location: '', factoryCode: '' }
  dialogVisible.value = true
}

async function submitForm() {
  await formRef.value.validate()
  if (form.value.id) await terminalApi.update(form.value)
  else await terminalApi.create(form.value)
  ElMessage.success('保存成功')
  dialogVisible.value = false
  load()
}

onMounted(async () => {
  load()
  plantList.value = await plantApi.codes()
})
</script>
