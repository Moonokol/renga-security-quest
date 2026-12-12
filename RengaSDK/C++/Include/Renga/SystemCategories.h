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
  namespace SystemCategories
  {
    /** \addtogroup Constants Constants
    *  @{
    */

    /** \addtogroup SystemCategories System categories
    *  @{
    */

    /*!
    \brief Unheated potable water distribution system.
    */
    const GUID DomesticColdWater = {0x5fb17679, 0xfb58, 0x4334, {0xad, 0x64, 0x61, 0xee, 0x70, 0xf9, 0x3c, 0x73}};

    /*!
    \brief Heated potable water distribution system.
    */
    const GUID DomesticHotWater = {0x5d30e610, 0xc90e, 0x4131, {0x84, 0x20, 0x4e, 0x14, 0x07, 0xd9, 0x27, 0xa2}};

    /*!
    \brief Sewage collection system.
    */
    const GUID DomesticSewage = {0x846b0ccf, 0x2d2c, 0x4969, {0x9d, 0x4d, 0x80, 0xc6, 0xa9, 0x9e, 0xca, 0x7c}};

    /*!
    \brief Exhaust air collection system for removing stale or noxious air from one or more spaces.
    */
    const GUID Exhaust = {0xd79acdf6, 0x7b03, 0x4d3b, {0x99, 0xad, 0xba, 0xa0, 0x26, 0xcb, 0xa6, 0x13}};

    /*!
    \brief Water fire protection system.
    */
    const GUID Firewater = {0x79c87e30, 0xe47a, 0x417e, {0xbc, 0x42, 0xe4, 0xe9, 0x75, 0xe3, 0x2e, 0x95}};

    /*!
    \brief Gas-phase materials such as methane or natural gas system.
    */
    const GUID Gas = {0x253272fd, 0x8f97, 0x44f9, {0xbd, 0x8a, 0xeb, 0xa2, 0x26, 0x85, 0xb4, 0x8e}};

    /*!
    \brief Gaseous fire suppression, use of inert gases and chemical agents to extinguish fires.
    */
    const GUID GaseousFireSuppression = {0x534ee7c8, 0x1a8b, 0x4c13, {0xae, 0xd0, 0x4e, 0x5d, 0x2d, 0x40, 0x57, 0x76}};

    /*!
    \brief Water or steam heated from a boiler and circulated through radiators.
    */
    const GUID Heating = {0xbd8b0304, 0x08d5, 0x46f2, {0x83, 0x02, 0x1f, 0x01, 0x00, 0x07, 0x03, 0xf5}};

    /*!
    \brief Unheated potable water distribution system for industrial purposes.
    */
    const GUID IndustrialColdWater = {0xa3bd2140, 0xf051, 0x441a, {0x8e, 0x6e, 0x50, 0xcf, 0xd3, 0x2e, 0x62, 0x7a}};

    /*!
    \brief Heated potable water distribution system for industrial purposes.
    */
    const GUID IndustrialHotWater = {0xb10b5bf4, 0x29a6, 0x4000, {0xad, 0x13, 0xb6, 0x5d, 0x5c, 0x21, 0x45, 0xda}};

    /*!
    \brief Industrial wastewater that is produced by industries as an undesirable by-product.
    */
    const GUID IndustrialSewage = {0x101c7d57, 0x93cf, 0x47e0, {0x86, 0x77, 0x37, 0x8f, 0x97, 0x29, 0x96, 0x62}};

    /*!
    \brief A circuit dedicated for lighting, such as a fixture having sockets for lamps.
    */
    const GUID LightingCircuit = {0xb52d3d9e, 0x7fad, 0x4806, {0x9f, 0xb6, 0x43, 0xc4, 0x82, 0x4a, 0x08, 0x66}};

    /*!
    \brief User-defined duct systems.
    */
    const GUID OtherDuctSystem = {0x4a3350ce, 0xd47a, 0x43c4, {0xa4, 0xa5, 0xa8, 0x85, 0xf7, 0x09, 0x85, 0x2a}};

    /*!
    \brief User-defined electrical systems.
    */
    const GUID OtherElectricalSystem = {0x68e42245, 0xb06c, 0x4698, {0x8a, 0x91, 0xc4, 0x23, 0x8c, 0x3d, 0xe0, 0xe4}};

    /*!
    \brief User-defined pipe systems.
    */
    const GUID OtherPipeSystem = {0x6a969910, 0xfc2b, 0x44d3, {0xb4, 0x74, 0x92, 0x89, 0x55, 0xd4, 0xca, 0x4d}};

    /*!
    \brief A circuit for delivering electrical power.
    */
    const GUID PowerCircuit = {0x57464fee, 0x9d42, 0x4854, {0xb6, 0x65, 0x12, 0xc1, 0x49, 0x00, 0x5b, 0xd1}};

    /*!
    \brief Pressurisation is used to supply fresh air to any area of refuge, designated emergency evacuation or egress route.
    */
    const GUID Pressurization = {0x708e1a09, 0x58f4, 0x47f9, {0x97, 0x17, 0xda, 0x2d, 0xee, 0x5f, 0x0e, 0x51}};

    /*!
    \brief Rainwater resulting from precipitation which directly falls on a parcel.
    */
    const GUID Rainwater = {0xf5c48227, 0xa0ee, 0x4192, {0x86, 0xa9, 0xcc, 0xb2, 0xeb, 0x0b, 0x67, 0x18}};

    /*!
    \brief Smoke exhaust is used to remove smoke from buildings to enable emergency evacuation as well as improved firefighting.
    */
    const GUID SmokeExhaust = {0x1ee4b2e9, 0x6176, 0x4063, {0x88, 0x8a, 0xe1, 0x06, 0x69, 0x56, 0xdf, 0x92}};

    /*!
    \brief Vacuum distribution system.
    */
    const GUID Vacuum = {0x6e5c471d, 0x4314, 0x4a62, {0x98, 0x72, 0x9c, 0x1b, 0x6b, 0xe9, 0x44, 0x24}};

    /*!
    \brief Ventilation air distribution system involved in either the exchange of air to the outside as well as circulation of air within a building.
    */
    const GUID Ventilation = {0xd30973b8, 0xa244, 0x4c4f, {0x91, 0xa9, 0xa0, 0x33, 0xed, 0x23, 0x36, 0xb6}};
    /** @}*/

    /** @}*/
  }
}