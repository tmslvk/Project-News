<template>
  <div class="section">
    <div class="container">
      <div class="columns is-mobile is-centered">
        <div class="column is-half">
          <div class="card p-5">
            <div class="level">
              <div class="level-left">
                <router-link
                  class="button"
                  to="/MainPage"
                >
                  {{ texts.backToFeed }}
                </router-link>
              </div>
            </div>

            <form @submit.prevent="fetchUsers">
              <h1 class="title has-text-centered">{{ texts.signupTitle }}</h1>
              <div class="field">
                <label class="label">{{ texts.username }}</label>
                <div class="control has-icons-left">
                  <input
                    v-model="user.username"
                    class="input"
                    type="text"
                    placeholder="e.g. Kiberslonyara"
                    :class="inputClass(v$.username)"
                  />
                  <span class="icon is-small is-left"><i class="fa-solid fa-user"></i></span>
                </div>
                <p
                  class="help is-danger"
                  v-if="v$.username.$error"
                >
                  {{ v$.username.$errors[0].$message }}
                </p>
              </div>

              <div class="field">
                <label class="label">{{ texts.firstname }}</label>
                <div class="control has-icons-left">
                  <input
                    v-model="user.firstname"
                    class="input"
                    type="text"
                    :class="inputClass(v$.firstname)"
                  />
                  <span class="icon is-small is-left"><i class="fa-solid fa-f"></i></span>
                </div>
                <p
                  class="help is-danger"
                  v-if="v$.firstname.$error"
                >
                  {{ v$.firstname.$errors[0].$message }}
                </p>
              </div>

              <div class="field">
                <label class="label">{{ texts.lastname }}</label>
                <div class="control has-icons-left">
                  <input
                    v-model="user.lastname"
                    class="input"
                    type="text"
                    :class="inputClass(v$.lastname)"
                  />
                  <span class="icon is-small is-left"><i class="fa-solid fa-l"></i></span>
                </div>
                <p
                  class="help is-danger"
                  v-if="v$.lastname.$error"
                >
                  {{ v$.lastname.$errors[0].$message }}
                </p>
              </div>

              <div class="field">
                <label class="label">{{ texts.email }}</label>
                <div class="control has-icons-left">
                  <input
                    v-model="user.email"
                    class="input"
                    type="email"
                    placeholder="you@example.com"
                    :class="inputClass(v$.email)"
                  />
                  <span class="icon is-small is-left"><i class="fas fa-envelope"></i></span>
                </div>
                <p
                  class="help is-danger"
                  v-if="v$.email.$error"
                >
                  {{ v$.email.$errors[0].$message }}
                </p>
                <p
                  class="help is-danger"
                  v-if="emailError"
                >{{ texts.emailTaken }}</p>
              </div>

              <div class="field">
                <label class="label">{{ texts.password }}</label>
                <div class="control has-icons-left">
                  <input
                    v-model="user.password"
                    :type="passwordVisible ? 'text' : 'password'"
                    class="input"
                    placeholder="********"
                    :class="inputClass(v$.password)"
                  />
                  <span class="icon is-small is-left"><i class="fas fa-lock"></i></span>
                </div>
                <p
                  class="help is-danger"
                  v-if="v$.password.$error"
                >
                  {{ v$.password.$errors[0].$message }}
                </p>
              </div>
              <div class="field is-grouped is-grouped-right">
                <button
                  class="button is-link"
                  :disabled="emailError || emailChecking"
                >
                  {{ texts.signup }}
                </button>
                <p
                  v-if="serverError"
                  class="notification is-danger mt-4"
                >
                  {{ serverError }}
                </p>
              </div>

            </form>

          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { reactive, ref, watch, computed } from "vue";
import useVuelidate from "@vuelidate/core";
import { required, email, minLength } from "@vuelidate/validators";
import { passwordComplexityValidator } from "../scripts/validator.js";
import axios from "axios";
import { useStore } from "vuex";
import { useRouter } from "vue-router";
import { textsData } from "@/resources/translations.js";

export default {
  setup() {
    const store = useStore();
    const router = useRouter();

    const user = reactive({
      username: "",
      firstname: "",
      lastname: "",
      email: "",
      password: "",
    });

    const serverError = ref("");
    const emailError = ref(false);
    const emailChecking = ref(false);
    const passwordVisible = ref(false);
    let debounceTimer = null;

    const texts = computed(() => {
      const lang = store.state.language || "en";
      return textsData[lang.toLowerCase()] || {};
    });

    const rules = {
      username: { required, minLength: minLength(3) },
      firstname: { required },
      lastname: { required },
      email: { required, email },
      password: {
        required,
        minLength: minLength(8),
        passwordComplexityValidator,
      },
    };

    const v$ = useVuelidate(rules, user);

    const inputClass = (field) =>
      field.$error
        ? "is-danger"
        : !field.$invalid && field.$model
        ? "is-success"
        : "";

    watch(
      () => user.email,
      (value) => {
        clearTimeout(debounceTimer);
        emailError.value = false;
        if (!value || v$.value.email.$invalid) return;
        debounceTimer = setTimeout(async () => {
          emailChecking.value = true;
          try {
            const res = await axios.get(
              `https://localhost:7154/api/Auth/check-email?email=${value}`
            );
            emailError.value = !res.data.available;
          } catch {
            emailError.value = false;
          }
          emailChecking.value = false;
        }, 600);
      }
    );

    const togglePassword = () =>
      (passwordVisible.value = !passwordVisible.value);

    const fetchUsers = async () => {
      serverError.value = "";
      const isValid = await v$.value.$validate();
      if (!isValid || emailError.value) return;

      try {
        await axios.post("https://localhost:7154/api/Auth/register", user);
        router.push("/Login");
      } catch (error) {
        const msg = error.response?.data || "";
        if (msg.includes("Email already exists"))
          serverError.value = texts.value.emailTaken;
        else if (msg.includes("Username already exists"))
          serverError.value = texts.value.usernameTaken;
        else serverError.value = texts.value.registrationFailed;
      }
    };

    return {
      user,
      v$,
      emailError,
      emailChecking,
      serverError,
      passwordVisible,
      togglePassword,
      inputClass,
      fetchUsers,
      texts,
    };
  },
};
</script>
