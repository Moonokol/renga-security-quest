/*
 * This file is part of Renga COM SDK.
 *
 * Copyright Renga Software LLC, 2026. All rights reserved.
 *
 * RENGA SOFTWARE LLC PROVIDES THIS PROGRAM "AS IS" AND WITH ALL FAULTS. 
 * RENGA SOFTWARE LLC DOES NOT WARRANT THAT THE OPERATION OF THE PROGRAM WILL BE
 * UNINTERRUPTED OR ERROR FREE.
 */

#pragma once

#include <OAIdl.h>
#include <OCIdl.h>


namespace Renga
{
  namespace detail
  {
    template <typename T>
    class EventSource : public T
    {
    protected:
      DWORD m_dwCookie;
      LPCONNECTIONPOINT m_pConnPt;
      LPUNKNOWN m_pContainer;

    public:
      EventSource(LPUNKNOWN pObject);
      virtual ~EventSource();

      int Advise();
      void Unadvise();

    protected:
      // IUnknown
      COM_DECLSPEC_NOTHROW ULONG STDMETHODCALLTYPE AddRef() override;
      COM_DECLSPEC_NOTHROW ULONG STDMETHODCALLTYPE Release() override;
      STDMETHOD(QueryInterface)(
          /*[in] */ REFIID riid,
          /* [iid_is][out] */ _COM_Outptr_ void __RPC_FAR* __RPC_FAR* ppvObject) override;

      // IDispatch
      STDMETHOD(GetTypeInfoCount)(unsigned int*) override;
      STDMETHOD(GetTypeInfo)(unsigned int, LCID, ITypeInfo**) override;
      STDMETHOD(GetIDsOfNames)(REFIID, LPOLESTR*, unsigned int, LCID, DISPID*) override;
    };


    template <typename T>
    inline EventSource<T>::EventSource(LPUNKNOWN pObject) : m_dwCookie(0),
                                                            m_pConnPt(nullptr),
                                                            m_pContainer(pObject)
    {
      if (m_pContainer)
        m_pContainer->AddRef();

      Advise();
    }

    template <typename T>
    inline EventSource<T>::~EventSource()
    {
      Unadvise();

      if (m_pContainer)
      {
        m_pContainer->Release();
        m_pContainer = NULL;
      }
    }

    template <typename T>
    inline int EventSource<T>::Advise()
    {
      LPCONNECTIONPOINTCONTAINER lpContainer = NULL;
      if (SUCCEEDED(m_pContainer->QueryInterface(IID_IConnectionPointContainer, (LPVOID*)&lpContainer)))
      {
        if (lpContainer && SUCCEEDED(lpContainer->FindConnectionPoint(__uuidof(T), &m_pConnPt)))
        {
          m_pConnPt->Advise(this, &m_dwCookie);
        }
        lpContainer->Release();
      }
      return 0;
    }

    template <typename T>
    inline void EventSource<T>::Unadvise()
    {
      if (m_pConnPt)
      {
        m_pConnPt->Unadvise(m_dwCookie);
        m_pConnPt->Release();
        m_pConnPt = NULL;
      }
      m_dwCookie = 0;
    }

    template <typename T>
    inline COM_DECLSPEC_NOTHROW ULONG EventSource<T>::AddRef()
    {
      return 1;
    }

    template <typename T>
    inline COM_DECLSPEC_NOTHROW ULONG EventSource<T>::Release()
    {
      return 1;
    }

    template <typename T>
    inline STDMETHODIMP EventSource<T>::QueryInterface(REFIID riid, void** ppvObject)
    {
      if (IID_IUnknown == riid || IID_IDispatch == riid || __uuidof(T) == riid)
      {
        *ppvObject = this;
        return NOERROR;
      }
      return E_NOTIMPL;
    }

    template <typename T>
    inline STDMETHODIMP EventSource<T>::GetTypeInfoCount(unsigned int*)
    {
      return S_OK;
    }

    template <typename T>
    inline STDMETHODIMP EventSource<T>::GetTypeInfo(unsigned int, LCID, ITypeInfo**)
    {
      return S_OK;
    }

    template <typename T>
    inline STDMETHODIMP EventSource<T>::GetIDsOfNames(REFIID, LPOLESTR*, unsigned int, LCID, DISPID*)
    {
      return S_OK;
    }
  }
}