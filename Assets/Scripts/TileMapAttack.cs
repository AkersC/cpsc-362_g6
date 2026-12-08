using System;
using UnityEngine;

public class TileMapAttack : MonoBehaviour
{
    [SerializeField] private Transform trapTileMap;
    private bool isRushing;
    private float tileSpeed = 8;
    private bool stop = true;
    private float maxlocation = 20f;
    private Vector3 initialPosition;
  
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(!isRushing && collision.CompareTag("Player"))
        {
            isRushing = true;
        }

    }

    public void OnEnable()
    {
       PlayerRespawnEvents.Respawned += ResetTrap;
    }

    public void OnDisable()
    {
       PlayerRespawnEvents.Respawned -= ResetTrap;
    }

    private void Awake()
    {
        if (trapTileMap != null)
        {
            initialPosition = trapTileMap.position;
        }
    }

    private void ResetTrap()
    {
        isRushing = false;
        if (trapTileMap != null)
        {
            trapTileMap.position = initialPosition;
        }
    }

    private void FixedUpdate()
    {
        if (!isRushing || trapTileMap == null)
        {
            return;
        }

        Vector3 nextPos = trapTileMap.position + Vector3.up * (tileSpeed * Time.fixedDeltaTime);
        if (stop && nextPos.y >= maxlocation)
        {
            nextPos.y = maxlocation;
            trapTileMap.position = nextPos;
            isRushing = false;
            return;
        }

        trapTileMap.position = nextPos;

    }

}

