#pragma once

#include <functional>
#include <map>
#include <tuple>


namespace Renga
{
  namespace detail
  {
    template <typename CallbackType, typename Tuple, int Idx = 0>
    constexpr int typeIndex()
    {
      if constexpr (Idx >= std::tuple_size_v<Tuple>)
      {
        static_assert(Idx < std::tuple_size_v<Tuple>, "Type not found in tuple");
        return Idx;
      }
      else if constexpr (std::is_same_v<CallbackType, std::tuple_element_t<Idx, Tuple>>)
        return Idx;
      else
        return typeIndex<CallbackType, Tuple, Idx + 1>();
    }

    template <typename CallbackType, typename... CallbackTypes>
    constexpr int getTypeIndex()
    {
      return typeIndex<std::decay_t<CallbackType>, std::tuple<CallbackTypes...>>();
    }

    template <typename... CallbackTypes>
    class CallbackHolderMixin
    {
    protected:
      template <typename CallbackType>
      int subscribe(CallbackType callback)
      {
        auto& callbackMap     = getCallbackMap<CallbackType>();
        const auto callbackId = m_nextId++;
        callbackMap.emplace(callbackId, std::move(callback));
        return callbackId;
      }

      template <typename CallbackType>
      void unsubscribe(int callbackId)
      {
        auto& callbackMap = getCallbackMap<CallbackType>();
        callbackMap.erase(callbackId);
      }

      template <typename CallbackType, typename... Args>
      void fire(const Args&... args)
      {
        auto& callbackMap = getCallbackMap<CallbackType>();
        for (auto& [_, callback] : callbackMap)
          callback(args...);
      }

    private:
      template <typename CallbackType>
      constexpr decltype(auto) getCallbackMap()
      {
        constexpr auto index = getTypeIndex<CallbackType, CallbackTypes...>();
        return std::get<index>(m_callbackMaps);
      }

      int m_nextId = 0;
      std::tuple<std::map<int, CallbackTypes>...> m_callbackMaps;
    };
  }
}

#define RENGA_DECLARE_SDK_CALLBACK(ClassName, Function)                                                                \
  class ClassName                                                                                                      \
  {                                                                                                                    \
    Function m_fn;                                                                                                     \
                                                                                                                       \
  public:                                                                                                              \
    template <typename Func>                                                                                           \
      requires(!std::same_as<std::decay_t<Func>, ClassName> && std::constructible_from<Function, Func>)                \
    ClassName(Func&& fn) : m_fn(std::forward<Func>(fn))                                                                \
    {                                                                                                                  \
    }                                                                                                                  \
                                                                                                                       \
    template <typename... Args>                                                                                        \
    decltype(auto) operator()(Args&&... args) const                                                                    \
    {                                                                                                                  \
      return m_fn(std::forward<Args>(args)...);                                                                        \
    }                                                                                                                  \
  };