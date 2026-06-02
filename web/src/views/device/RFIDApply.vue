<template>
  <div class="page-container">
    <el-form :inline="true" :model="query" class="search-bar">
      <el-form-item label="申请号"><el-input v-model="query.applyNo" clearable placeholder="申请号" /></el-form-item>
      <el-form-item label="工厂代码"><el-input v-model="query.factoryCode" clearable placeholder="工厂代码" /></el-form-item>
      <el-form-item label="载具类型">
        <el-select v-model="query.vehicleType" clearable placeholder="全部" style="width: 120px">
          <el-option v-for="o in vehicleTypeOptions" :key="o.value" :label="o.label" :value="o.value" />
        </el-select>
      </el-form-item>
      <el-form-item label="标签类型">
        <el-select v-model="query.labelType" clearable placeholder="全部" style="width: 120px">
          <el-option v-for="o in labelTypeOptions" :key="o.value" :label="o.label" :value="o.value" />
        </el-select>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click="search">查询</el-button>
        <el-button @click="reset">重置</el-button>
      </el-form-item>
    </el-form>

    <div class="table-toolbar"><el-button type="primary" @click="openForm()">新增申请</el-button></div>

    <el-table :data="list" v-loading="loading" border stripe>
      <el-table-column type="index" label="#" width="50" />
      <el-table-column prop="applyNo" label="申请号" width="150" />
      <el-table-column prop="factoryCode" label="工厂" />
      <el-table-column prop="printLabelCount" label="打印数量" width="90" />
      <el-table-column label="载具类型" width="90"><template #default="{ row }">{{ labelOf(vehicleTypeOptions, row.vehicleType) }}</template></el-table-column>
      <el-table-column label="标签类型" width="90"><template #default="{ row }">{{ labelOf(labelTypeOptions, row.labelType) }}</template></el-table-column>
      <el-table-column prop="startSerialCode" label="起始流水码" />
      <el-table-column prop="endSerialCode" label="截止流水码" />
      <el-table-column prop="applyUser" label="申请人" width="100" />
      <el-table-column prop="applyTime" label="申请时间" width="160" />
      <el-table-column label="操作" width="90" fixed="right">
        <template #default="{ row }"><el-button link type="danger" @click="handleDelete(row)">删除</el-button></template>
      </el-table-column>
    </el-table>

    <div class="pagination-bar">
      <el-pagination background layout="total, sizes, prev, pager, next" :total="total"
        :current-page="pageNo" :page-size="pageSize" :page-sizes="[10, 20, 50, 100]"
        @current-change="onPageChange" @size-change="onSizeChange" />
    </div>

    <el-dialog v-model="dialogVisible" title="新增 RFID 标签打印申请" width="480px">
      <el-alert title="申请号与起止流水码由系统自动分配" type="info" :closable="false" style="margin-bottom: 12px" />
      <el-form ref="formRef" :model="form" :rules="rules" label-width="100px">
        <el-form-item label="工厂代码" prop="factoryCode"><el-input v-model="form.factoryCode" /></el-form-item>
        <el-form-item label="打印数量" prop="printLabelCount"><el-input-number v-model="form.printLabelCount" :min="1" /></el-form-item>
        <el-form-item label="载具类型" prop="vehicleType">
          <el-select v-model="form.vehicleType" style="width: 100%">
            <el-option v-for="o in vehicleTypeOptions" :key="o.value" :label="o.label" :value="o.value" />
          </el-select>
        </el-form-item>
        <el-form-item label="标签类型" prop="labelType">
          <el-select v-model="form.labelType" style="width: 100%">
            <el-option v-for="o in labelTypeOptions" :key="o.value" :label="o.label" :value="o.value" />
          </el-select>
        </el-form-item>
        <el-form-item label="申请人"><el-input v-model="form.applyUser" /></el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" @click="submitForm">提交申请</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { rfidApplyApi } from '@/api/modules'
import { useCrud } from '@/composables/useCrud'
import { vehicleTypeOptions, labelTypeOptions, labelOf } from '@/utils/enums'

const { loading, list, total, pageNo, pageSize, query, load, search, reset, onPageChange, onSizeChange, handleDelete } =
  useCrud(rfidApplyApi, { applyNo: '', factoryCode: '', vehicleType: null, labelType: null })

const dialogVisible = ref(false)
const formRef = ref()
const form = ref({})
const rules = {
  factoryCode: [{ required: true, message: '请输入工厂代码', trigger: 'blur' }],
  printLabelCount: [{ required: true, message: '请输入打印数量', trigger: 'blur' }]
}

function openForm() {
  form.value = { factoryCode: '', printLabelCount: 1, vehicleType: 1, labelType: 1, applyUser: '' }
  dialogVisible.value = true
}

async function submitForm() {
  await formRef.value.validate()
  const res = await rfidApplyApi.create(form.value)
  ElMessage.success(`申请成功，单号 ${res.applyNo}，流水码 ${res.startSerialCode} ~ ${res.endSerialCode}`)
  dialogVisible.value = false
  load()
}

onMounted(load)
</script>
