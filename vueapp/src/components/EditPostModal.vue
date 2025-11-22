<template>
  <div
    class="modal"
    :class="{ 'is-active': modelValue }"
  >
    <div
      class="modal-background"
      @click="close"
    ></div>

    <div class="modal-card">
      <header class="modal-card-head">
        <p class="modal-card-title">{{ texts.title }}</p>
        <button
          class="delete"
          @click="close"
        ></button>
      </header>

      <section class="modal-card-body">
        <div class="field">
          <label class="label">{{ texts.title }}</label>
          <input
            class="input"
            v-model="form.title"
          />
        </div>
        <div class="field">
          <label class="label">{{ texts.subtitle }}</label>
          <input
            class="input"
            v-model="form.subtitle"
          />
        </div>
        <div class="field">
          <label class="label">{{ texts.imageUrl }}</label>
          <input
            class="input"
            v-model="form.imageUrl"
          />
        </div>
        <div class="field">
          <label class="label">{{ texts.content }}</label>
          <textarea
            class="textarea"
            rows="6"
            v-model="form.content"
          ></textarea>
        </div>
        <p class="has-text-danger">{{ errorMessage }}</p>
      </section>

      <footer class="modal-card-foot">
        <button
          class="button is-success"
          @click="save"
        >{{ texts.publish }}</button>
        <button
          class="button"
          @click="close"
        >{{ texts.cancel }}</button>
      </footer>
    </div>
  </div>
</template>

<script setup>
import { ref, watch, computed } from "vue";
import axios from "axios";
import { useStore } from "vuex";
import { textsData } from "../resources/translations.js";

const props = defineProps({ modelValue: Boolean, post: Object });
const emit = defineEmits(["update:modelValue", "saved"]);

const store = useStore();
const texts = computed(() => textsData[store.state.language.toLowerCase()]);
const form = ref({});
const payload = {
  Title: form.value.title,
  Subtitle: form.value.subtitle,
  Content: form.value.content,
  ImageUrl: form.value.imageUrl,
};

const errorMessage = ref("");

watch(
  () => props.post,
  () => (form.value = { ...props.post }),
  { immediate: true }
);

const close = () => emit("update:modelValue", false);

const save = async () => {
  try {
    const token = localStorage.getItem("token");
    if (!props.post?.id) throw new Error("Post ID not found");

    const payload = {
      Title: form.value.title,
      Subtitle: form.value.subtitle,
      Content: form.value.content,
      ImageUrl: form.value.imageUrl,
    };

    await axios.post(
      `https://localhost:7154/api/Profile/update/${props.post.id}`,
      payload,
      {
        headers: { Authorization: `Bearer ${token}` },
      }
    );

    emit("saved");
    close();
  } catch (err) {
    const lang = store.state.language.toLowerCase();
    errorMessage.value =
      (lang === "ru" ? "Ошибка: " : "Error: ") +
      (err.response?.data ||
        (lang === "ru" ? "Неизвестная ошибка" : "Unknown error"));
  }
};
</script>

<style scoped>
.modal-card {
  width: 600px;
  max-width: 95vw;
}
</style>
