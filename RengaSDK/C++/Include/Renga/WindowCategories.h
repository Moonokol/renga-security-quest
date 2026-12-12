/*
 * This file is part of Renga COM SDK.
 *
 * Copyright Renga Software LLC, 2025. All rights reserved.
 *
 * RENGA SOFTWARE LLC PROVIDES THIS PROGRAM "AS IS" AND WITH ALL FAULTS.
 * RENGA SOFTWARE LLC DOES NOT WARRANT THAT THE OPERATION OF THE PROGRAM WILL BE
 * UNINTERRUPTED OR ERROR FREE.
 */

#pragma once


namespace Renga
{
  namespace WindowCategories
  {
    /** \addtogroup Constants Constants
    *  @{
    */

    /** \addtogroup WindowCategories Window categories
    *  @{
    */

    /*!
    \brief An opening without any placeholder.
    */
    const GUID Opening = {0xd01c7085, 0x4984, 0x4789, {0xb0, 0x09, 0x92, 0xd7, 0xf2, 0xf0, 0xb2, 0xc1}};

    /*!
    \brief Another type of window.
    */
    const GUID Other = {0xf9e27c1c, 0xe123, 0x4a7e, {0x90, 0x7f, 0x18, 0x46, 0x6c, 0x5c, 0xfe, 0x2a}};

    /*!
    \brief A window with a placeholder (frame glass etc.).
    */
    const GUID Window = {0xbd23e918, 0x332c, 0x4c8a, {0x80, 0xe9, 0x92, 0x31, 0xb8, 0xe1, 0x8f, 0x50}};
    /** @}*/

    /** @}*/
  }
}