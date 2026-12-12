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
  namespace DoorCategories
  {
    /** \addtogroup Constants Constants
    *  @{
    */

    /** \addtogroup DoorCategories Door categories
    *  @{
    */

    /*!
    \brief A door with a placeholder (typically a leaf).
    */
    const GUID Door = {0x80c34eed, 0x5232, 0x4cd7, {0x89, 0x25, 0x17, 0x7e, 0xe0, 0x29, 0x34, 0xd8}};

    /*!
    \brief An opening without any placeholder.
    */
    const GUID Opening = {0x5a4a5eb1, 0x14df, 0x4a2a, {0x8f, 0x83, 0x23, 0x1e, 0x31, 0xfc, 0x41, 0xb5}};

    /*!
    \brief Another type of door.
    */
    const GUID Other = {0xa7a8e180, 0x242a, 0x47e7, {0x8f, 0x79, 0x9e, 0xb6, 0xbc, 0x0c, 0xaf, 0x50}};
    /** @}*/

    /** @}*/
  }
}