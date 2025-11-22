<template>
  <div
    class="modal"
    :class="{ 'is-active': isActive }"
  >
    <div
      class="modal-background"
      @click="close"
    ></div>

    <div class="modal-card">
      <header class="modal-card-head">
        <p class="modal-card-title">{{ texts.createPost }}</p>
        <button
          class="delete"
          @click="close"
        ></button>
      </header>

      <section class="modal-card-body">
        <div class="field">
          <label class="label">{{ texts.title }}</label>
          <div class="control">
            <input
              v-model="post.title"
              class="input"
            />
          </div>
        </div>

        <div class="field">
          <label class="label">{{ texts.subtitle }}</label>
          <div class="control">
            <input
              v-model="post.subtitle"
              class="input"
            />
          </div>
        </div>

        <div class="field">
          <label class="label">{{ texts.imageUrl }}</label>
          <div class="control">
            <input
              v-model="post.imageUrl"
              class="input"
            />
          </div>
        </div>

        <div class="field">
          <label class="label">{{ texts.content }}</label>
          <div class="control">
            <textarea
              v-model="post.content"
              class="textarea"
              rows="6"
            ></textarea>
          </div>
        </div>

        <p
          v-if="errorMessage"
          class="has-text-danger"
        >{{ errorMessage }}</p>
      </section>

      <footer class="modal-card-foot">
        <button
          class="button is-success"
          @click="submit"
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
import { reactive, ref, computed } from "vue";
import axios from "axios";
import { useStore } from "vuex";
import { textsData } from "../resources/translations.js";
import { jwtDecode } from "jwt-decode";

// Props и события
const props = defineProps({ isActive: Boolean });
const emit = defineEmits(["close", "posted"]);
const CLAIMS = {
  ID: "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier",
  NAME: "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name",
  EMAIL: "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress",
};
const store = useStore();
const texts = computed(() => textsData[store.state.language.toLowerCase()]);

// Получаем данные пользователя из токена
const token = localStorage.getItem("token");
let userId = null;
let username = "";
const decoded = jwtDecode(token);
console.log(decoded);
if (token) {
  const decoded = jwtDecode(token);
  console.log(decoded);

  userId = decoded[CLAIMS.ID];
  username = decoded[CLAIMS.NAME];
  console.log("DECODED FULL:", JSON.stringify(decoded, null, 2));
  console.log(userId, username);
}
console.log(userId, username);

// Состояние нового поста
const post = reactive({
  title: "",
  subtitle: "",
  content: "",
  imageUrl: "",
  userId,
  author: { id: userId, username },
});

const errorMessage = ref("");

const close = () => emit("close");

const submit = async () => {
  if (!post.title || !post.content) {
    errorMessage.value =
      store.state.language === "RU"
        ? "Заполните обязательные поля"
        : "Fill in required fields";
    return;
  }
  const payload = {
    title: post.title,
    subtitle: post.subtitle,
    imageUrl: post.imageUrl,
    content: post.content,
  };
  try {
    const res = await axios.post(
      "https://localhost:7154/api/profile/post",
      payload,
      {
        headers: { Authorization: `Bearer ${token}` },
      }
    );
    console.log("Posting post:", payload);
    emit("posted", res.data);
    close();
  } catch (err) {
    console.error(err);
    errorMessage.value =
      (store.state.language === "RU" ? "Ошибка: " : "Error: ") +
      (err.response?.data ||
        (store.state.language === "RU"
          ? "Неизвестная ошибка"
          : "Unknown error"));
  }
};
</script>

<style scoped>
.modal-card {
  width: 600px;
  max-width: 95vw;
}
</style>
